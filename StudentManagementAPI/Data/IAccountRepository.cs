
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public interface IAccountRepository
    {
        bool Register(Account account);

        Account? GetByEmail(string email);
    }
}
