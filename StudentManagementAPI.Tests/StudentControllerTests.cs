
using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManagementAPI.Controllers;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using Xunit;

namespace StudentManagementAPI.Tests
{
    public class StudentControllerTests
    {
        private readonly Mock<IStudentRepository> _mockRepository;
        private readonly StudentsController _controller;

        public StudentControllerTests()
        {
            _mockRepository = new Mock<IStudentRepository>();
            _controller = new StudentsController(_mockRepository.Object);
        }

        // Test 1: Get all students successfully
        [Fact]
        public void GetAllStudents_ReturnsOkResult()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student
                {
                    StudentId = 1,
                    Name = "Arun",
                    Age = 21,
                    Email = "arun@gmail.com",
                    Course = "Computer Science"
                }
            };

            _mockRepository.Setup(r => r.GetAll())
                           .Returns(students);

            // Act
            var result = _controller.GetAllStudents();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedStudents = Assert.IsType<List<Student>>(okResult.Value);

            Assert.Single(returnedStudents);
            Assert.Equal("Arun", returnedStudents[0].Name);
        }

        // Test 2: Get student by valid ID
        [Fact]
        public void GetStudentById_ValidId_ReturnsStudent()
        {
            // Arrange
            var student = new Student
            {
                StudentId = 1,
                Name = "Arun",
                Age = 21,
                Email = "arun@gmail.com",
                Course = "Computer Science"
            };

            _mockRepository.Setup(r => r.GetById(1))
                           .Returns(student);

            // Act
            var result = _controller.GetStudentById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedStudent = Assert.IsType<Student>(okResult.Value);

            Assert.Equal(1, returnedStudent.StudentId);
            Assert.Equal("Arun", returnedStudent.Name);
        }

        // Test 3: Get student with invalid ID
        [Fact]
        public void GetStudentById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetById(100))
                           .Returns((Student?)null);

            // Act
            var result = _controller.GetStudentById(100);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        // Test 4: Add a student successfully
        [Fact]
        public void AddStudent_ValidStudent_ReturnsOk()
        {
            // Arrange
            var student = new Student
            {
                Name = "Sneha",
                Age = 22,
                Email = "sneha@gmail.com",
                Course = "Data Science"
            };

            _mockRepository.Setup(r => r.Add(student))
                           .Returns(true);

            // Act
            var result = _controller.AddStudent(student);

            // Assert
            Assert.IsType<OkObjectResult>(result);

            _mockRepository.Verify(
                r => r.Add(student),
                Times.Once
            );
        }

        // Test 5: Update with mismatched student ID
        [Fact]
        public void UpdateStudent_MismatchedId_ReturnsBadRequest()
        {
            // Arrange
            var student = new Student
            {
                StudentId = 2,
                Name = "Priya",
                Age = 22,
                Email = "priya@gmail.com",
                Course = "IT"
            };

            // Act
            var result = _controller.UpdateStudent(1, student);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);

            _mockRepository.Verify(
                r => r.Update(It.IsAny<Student>()),
                Times.Never
            );
        }

        // Test 6: Delete a student successfully
        [Fact]
        public void DeleteStudent_ValidId_ReturnsOk()
        {
            // Arrange
            _mockRepository.Setup(r => r.Delete(1))
                           .Returns(true);

            // Act
            var result = _controller.DeleteStudent(1);

            // Assert
            Assert.IsType<OkObjectResult>(result);

            _mockRepository.Verify(
                r => r.Delete(1),
                Times.Once
            );
        }

        // Test 7: Repository throws an exception
        [Fact]
        public void GetAllStudents_RepositoryThrowsException_PropagatesException()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAll())
                           .Throws(new InvalidOperationException("Database error"));

            // Act and Assert
            var exception = Assert.Throws<InvalidOperationException>(
                () => _controller.GetAllStudents()
            );

            Assert.Equal("Database error", exception.Message);
        }

        // Test 8: Delete a student that does not exist
        [Fact]
        public void DeleteStudent_InvalidId_ReturnsNotFound()
        {
            // Arrange
            _mockRepository.Setup(r => r.Delete(100))
                           .Returns(false);

            // Act
            var result = _controller.DeleteStudent(100);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

    }
}
