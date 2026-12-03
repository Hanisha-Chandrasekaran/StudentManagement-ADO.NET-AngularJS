using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentsController(IStudentRepository repository)
        {
            _repository = repository;
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var students = _repository.GetAll();
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _repository.GetById(id);

            if (student == null)
                return NotFound("Student not found.");

            return Ok(student);
        }

        // POST: api/students
        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            bool result = _repository.Add(student);

            if (result)
                return Ok("Student added successfully.");

            return BadRequest("Unable to add student.");
        }

        // PUT: api/students/1
        [Authorize(Roles = "Teacher")]
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            if (id != student.StudentId)
                return BadRequest("Student ID mismatch.");

            bool result = _repository.Update(student);

            if (result)
                return Ok("Student updated successfully.");

            return NotFound("Student not found.");
        }

        // DELETE: api/students/1
        [Authorize(Roles = "Teacher")]
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            bool result = _repository.Delete(id);

            if (result)
                return Ok("Student deleted successfully.");

            return NotFound("Student not found.");
        }
    }
}
