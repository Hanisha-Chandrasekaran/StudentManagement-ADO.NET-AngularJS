
using Microsoft.Data.SqlClient;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class AccountRepository : IAccountRepository
    {
        private readonly DbHelper _dbHelper;

        public AccountRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public bool Register(Account account)
        {
            using SqlConnection connection = _dbHelper.GetConnection();

            string query = @"INSERT INTO Accounts
                (Name, DOB, Designation, Email, PasswordHash)
                VALUES
                (@Name, @DOB, @Designation, @Email, @PasswordHash)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", account.Name);
            command.Parameters.AddWithValue("@DOB", account.DOB);
            command.Parameters.AddWithValue("@Designation", account.Designation);
            command.Parameters.AddWithValue("@Email", account.Email);
            command.Parameters.AddWithValue("@PasswordHash", account.PasswordHash);

            connection.Open();

            return command.ExecuteNonQuery() > 0;
        }

        public Account? GetByEmail(string email)
        {
            using SqlConnection connection = _dbHelper.GetConnection();

            string query = @"SELECT AccountId, Name, DOB,
                Designation, Email, PasswordHash
                FROM Accounts
                WHERE Email = @Email";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", email);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Account
                {
                    AccountId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    DOB = reader.GetDateTime(2),
                    Designation = reader.GetString(3),
                    Email = reader.GetString(4),
                    PasswordHash = reader.GetString(5)
                };
            }

            return null;
        }
    }
}
