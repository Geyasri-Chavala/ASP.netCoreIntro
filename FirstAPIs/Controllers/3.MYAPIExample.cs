using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Introduction.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        // In-memory data (acts like database)
        private static List<Student> students = new List<Student>()
        {
            new Student { Id = 1, Name = "Geya", Course = "DotNet", Fees = 25000 },
            new Student { Id = 2, Name = "Sri", Course = "Java", Fees = 30000 },
            new Student { Id = 3, Name = "Chavala", Course = "Python", Fees = 20000 }
        };

        // GET: https://localhost:7127/api/Student
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }

        // GET: https://localhost:7127/api/Student/1
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            Student student = null;

            foreach (Student s in students)
            {
                if (s.Id == id)
                {
                    student = s;
                    break;
                }
            }

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }
    }

    // ===== Model (same file) =====
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public int Fees { get; set; }
    }
}
