using ContosoUniversity.Data;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContosoUniversity.Controllers
{
    public class StudentController : Controller
    {

        private readonly SchoolContext _context;
        private ILogger<StudentController> _logger;
        public StudentController(SchoolContext context, ILogger<StudentController> logger)
        {
            _context = context;
            _logger = logger;
            
        }



        public IActionResult Index()
        {
            var students = _context.Student.ToList();
            _logger.LogInformation("Index action called, retrieved {Count} students.", students.Count);
            return View(students);
        }
        public IActionResult Details(int id)
        {
            var student = _context.Student.Find(id);
            if (student == null)
            {
                _logger.LogWarning("Student with ID {Id} not found.", id);
                return NotFound();
            }
            return View(student);
        }
        public IActionResult Create()
        {
            _context.Student.Add(new Student { FirstMidName = "New", LastName = "Student", EnrollmentDate = DateTime.Now });
            _context.SaveChanges();
            _logger.LogInformation("Created a new student.");
            return RedirectToAction("Index");
            }
        public IActionResult Edit(int id)
            {
            var student = _context.Student.Find(id);
            if (student == null)
            {
                _logger.LogWarning("Student with ID {Id} not found for edit.", id);
                return NotFound();
            }
            student.LastName = "UpdatedLastName";
            _context.SaveChanges();
            _logger.LogInformation("Updated student with ID {Id}.", id);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var student = _context.Student.Find(id);
            if (student == null)
            {
                _logger.LogWarning("Student with ID {Id} not found for deletion.", id);
                return NotFound();
            }
            _context.Student.Remove(student);
            _context.SaveChanges();
            _logger.LogInformation("Deleted student with ID {Id}.", id);
            return RedirectToAction("Index");
        }
        }
    }
