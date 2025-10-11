using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace UnitTests
{
    public class EnrollmentServiceTest
    {
        [Fact]
        public void GetEnrollmentsDetails_ValidEnrollment_ReturnsDetails()
        {
            var service = new ContosoUniversity.Services.EnrollmentService();
            // Arrange
            var enrollment = new ContosoUniversity.Models.Enrollment
            {
                CourseID = 1,
                StudentID = 100,
                Grade = ContosoUniversity.Models.Grade.A
            };
            // Act
            var details = service.GetEnrollmentDetails(enrollment);
            // Assert
            Assert.Equal("Course ID: 1, Student ID: 100, Grade: A", details);
        }

        [Fact]
        public void IsPassingGrade_GradeA_ReturnsTrue()
        {
            var service = new ContosoUniversity.Services.EnrollmentService();
            // Arrange
            var enrollment = new ContosoUniversity.Models.Enrollment
            {
                Grade = ContosoUniversity.Models.Grade.A
            };
            // Act
            var isPassing = service.IsPassingGrade(enrollment);
            // Assert
            Assert.True(isPassing);
        }

        [Fact]
        public void GetStudentNameAndGrade_ValidEnrollment_ReturnsCorrectInfo()
        {
            var service = new ContosoUniversity.Services.EnrollmentService();
            // Arrange
            var enrollment = new ContosoUniversity.Models.Enrollment
            {
                Student = new ContosoUniversity.Models.Student
                {
                    FirstMidName = "Spongebob",
                    LastName = "Squarepants"
                },
                Grade = ContosoUniversity.Models.Grade.F
            };
            // Act
            var info = service.GetStudentNameAndGrade(enrollment);
            // Assert
            Assert.Equal("Student: Spongebob Squarepants, Grade: F", info);
        }
    }
}