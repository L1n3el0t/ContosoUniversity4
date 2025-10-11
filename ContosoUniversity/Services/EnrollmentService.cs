using ContosoUniversity.Models;

namespace ContosoUniversity.Services
{
    public class EnrollmentService
    {
        public EnrollmentService() { }

        // Add methods for enrollment operations here
        public string GetEnrollmentDetails(Enrollment enrollment)
        {
            return $"Course ID: {enrollment.CourseID}, Student ID: {enrollment.StudentID}, Grade: {enrollment.Grade}";
        }
        public bool IsPassingGrade(Enrollment enrollment)
        {
            if (enrollment.Grade.HasValue)
            {
                return enrollment.Grade.Value != Grade.F;
            }
            return false; // No grade means not passing
        }
        public string GetEnrollmentSummary(Enrollment enrollment)
        {
            return $"Enrollment ID: {enrollment.EnrollmentID}, {GetEnrollmentDetails(enrollment)}";
        }

        public string GetStudentNameAndGrade(Enrollment enrollment)
        {
            if (enrollment.Student != null)
            {
                var studentService = new StudentService();
                var studentName = studentService.GetStudentFullName(enrollment.Student);
                var grade = enrollment.Grade.HasValue ? enrollment.Grade.Value.ToString() : "No grade";
                return $"Student: {studentName}, Grade: {grade}";
            }
            return "Student information not available";
        }
    }
}