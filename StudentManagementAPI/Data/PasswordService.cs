
using Microsoft.AspNetCore.Identity;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class PasswordService
    {
        private readonly PasswordHasher<Account> _hasher =
            new PasswordHasher<Account>();

        public string HashPassword(Account account, string password)
        {
            return _hasher.HashPassword(account, password);
        }

        public bool VerifyPassword(Account account, string password)
        {
            var result = _hasher.VerifyHashedPassword(
                account,
                account.PasswordHash,
                password);

            return result != PasswordVerificationResult.Failed;
        }
    }
}
