
using Microsoft.Data.SqlClient;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DbHelper _dbHelper;

        public StudentRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        // Get all students
        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            using SqlConnection connection = _dbHelper.GetConnection();
            connection.Open();

            string query = "SELECT * FROM Students";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = Convert.ToInt32(reader["StudentId"]),
                    Name = reader["Name"].ToString()!,
                    Age = Convert.ToInt32(reader["Age"]),
                    Email = reader["Email"].ToString()!,
                    Course = reader["Course"].ToString()!
                });
            }

            return students;
        }

        // Get student by ID
        public Student? GetById(int id)
        {
            using SqlConnection connection = _dbHelper.GetConnection();
            connection.Open();

            string query = "SELECT * FROM Students WHERE StudentId = @StudentId";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentId", id);

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Student
                {
                    StudentId = Convert.ToInt32(reader["StudentId"]),
                    Name = reader["Name"].ToString()!,
                    Age = Convert.ToInt32(reader["Age"]),
                    Email = reader["Email"].ToString()!,
                    Course = reader["Course"].ToString()!
                };
            }

            return null;
        }

        // Add student
        public bool Add(Student student)
        {
            using SqlConnection connection = _dbHelper.GetConnection();
            connection.Open();

            string query = @"INSERT INTO Students (Name, Age, Email, Course)
                             VALUES (@Name, @Age, @Email, @Course)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@Course", student.Course);

            return command.ExecuteNonQuery() > 0;
        }

        // Update student
        public bool Update(Student student)
        {
            using SqlConnection connection = _dbHelper.GetConnection();
            connection.Open();

            string query = @"UPDATE Students
                             SET Name = @Name,
                                 Age = @Age,
                                 Email = @Email,
                                 Course = @Course
                             WHERE StudentId = @StudentId";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", student.StudentId);
            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@Course", student.Course);

            return command.ExecuteNonQuery() > 0;
        }

        // Delete student
        public bool Delete(int id)
        {
            using SqlConnection connection = _dbHelper.GetConnection();
            connection.Open();

            string query = "DELETE FROM Students WHERE StudentId = @StudentId";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentId", id);

            return command.ExecuteNonQuery() > 0;
        }
    }
}
