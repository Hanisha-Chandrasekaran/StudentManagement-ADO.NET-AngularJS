
using Microsoft.Data.SqlClient;
using System.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class StudentDataSetRepository
    {
        private readonly DbHelper _dbHelper;

        public StudentDataSetRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public DataSet GetAllStudents()
        {
            DataSet dataSet = new DataSet();

            using (SqlConnection connection = _dbHelper.GetConnection())
            {
                string query = @"
                    SELECT StudentId, Name, Age, Email, Course
                    FROM Students";

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(dataSet, "Students");
                }
            }

            return dataSet;
        }
    }
}
