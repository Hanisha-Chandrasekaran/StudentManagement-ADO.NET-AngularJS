
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository _repository;
        private readonly PasswordService _passwordService;
        private readonly JwtService _jwtService;

        public AccountController(
            IAccountRepository repository,
            PasswordService passwordService,
            JwtService jwtService)
        {
            _repository = repository;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.DOB.Date >= DateTime.Today)
                return BadRequest("Date of birth must be in the past.");

            var account = new Account
            {
                Name = request.Name,
                DOB = request.DOB,
                Designation = request.Designation,
                Email = request.Email
            };

            account.PasswordHash =
                _passwordService.HashPassword(account, request.Password);

            try
            {
                bool result = _repository.Register(account);

                if (result)
                    return Ok("Account registered successfully.");

                return BadRequest("Registration failed.");
            }
            catch (SqlException ex)
                when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict("Email is already registered.");
            }
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var account = _repository.GetByEmail(request.Email);

            if (account == null ||
                !_passwordService.VerifyPassword(account, request.Password))
            {
                return Unauthorized("Invalid email or password.");
            }

            string token = _jwtService.GenerateToken(account);

            return Ok(new
            {
                message = "Login successful.",
                token = token,
                name = account.Name,
                designation = account.Designation
            });
        }
    }
}
