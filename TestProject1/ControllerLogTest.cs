using ContosoUniversity.Controllers;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace UnitTests
{
    public class ControllerLogTest
    {

        [Fact]
        public void Log_Test()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;
            using (var context = new SchoolContext(options))
            {
                context.Student.Add(new Student { ID = 1, FirstMidName = "John", LastName = "Doe", EnrollmentDate = DateTime.Now });
                context.SaveChanges();
            }
            using (var context = new SchoolContext(options))
            {
                var loggerMock = new Mock<ILogger<StudentController>>();
                var controller = new StudentController(context, loggerMock.Object);
                // Act
                var result = controller.Index() as ViewResult;
                // Assert
                loggerMock.Verify(
                    x => x.Log(
                        LogLevel.Information,
                        It.IsAny<EventId>(),
                        It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Index action called, retrieved 1 students.")),
                        null,
                        It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                    Times.Once);
            }

            
                }
      
        }

    }


