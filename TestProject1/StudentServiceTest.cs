using Microsoft.CodeAnalysis.Host.Mef;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace TestProject1
{
    public class StudentServiceTest
    {
        [Fact]
        public void GetStudentFullName_ValidNames_ReturnsFullName()
        {
            var service = new ContosoUniversity.Services.StudentService();
            // Arrange
            var student = new ContosoUniversity.Models.Student
            {
                FirstMidName = "John",
                LastName = "Doe"
            };
            // Act
            var fullName = service.GetStudentFullName(student);
            // Assert
            Assert.Equal("John Doe", fullName);
        }

        [Fact]
        public void CalculateEnrollmentYear_ValidDate_ReturnsYear()
        {
            var service = new ContosoUniversity.Services.StudentService();
            // Arrange
            var student = new ContosoUniversity.Models.Student
            {
                EnrollmentDate = new DateTime(2020, 9, 1)
            };
            // Act
            var year = service.CalculateEnrollmentYear(student);
            // Assert
            Assert.Equal(2020, year);
        }

        [Fact]
        public void GetStudentInfo_ValidStudent_ReturnsCorrectInfo()
        {
            var service = new ContosoUniversity.Services.StudentService();
            // Arrange
            var student = new ContosoUniversity.Models.Student
            {
                FirstMidName = "Jane",
                LastName = "Smith",
                EnrollmentDate = new DateTime(2019, 9, 1)
            };
            // Act
            var info = service.GetStudentInfo(student);
            // Assert
            Assert.Equal("Name: Jane Smith, Enrollment Year: 2019", info);
        }

    }
}