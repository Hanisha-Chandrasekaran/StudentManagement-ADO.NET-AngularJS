
namespace StudentManagementAPI.Models
{
    public class Account
    {
        public int AccountId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime DOB { get; set; }

        public string Designation { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
    }
}
