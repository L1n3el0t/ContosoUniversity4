using ContosoUniversity.Models;

namespace ContosoUniversity.Services
{
    public class StudentService
    {
        public StudentService() { }
        // Add methods for student operations here
        
        public string GetStudentFullName(Student student)
        {
            return $"{student.FirstMidName} {student.LastName}";
        }

        public int CalculateEnrollmentYear(Student student)
        {
            return student.EnrollmentDate.Year;
        }

        public string GetStudentInfo(Student student)
        {
            return $"Name: {GetStudentFullName(student)}, Enrollment Year: {CalculateEnrollmentYear(student)}";
        }
    }
}
