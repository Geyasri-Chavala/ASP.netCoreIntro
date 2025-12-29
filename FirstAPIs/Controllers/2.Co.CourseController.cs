using Microsoft.AspNetCore.Mvc;

namespace ASP.NetCore_intro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentV5Controller : ControllerBase
    {
        // Simulated database
        private static List<StudentV5> _students = new()
        {
            new StudentV5 { Id = 201, Name = "Arjun", City = "Bangalore", Course = "React", Fee = 8000 },
            new StudentV5 { Id = 202, Name = "Meena", City = "Chennai", Course = "Angular", Fee = 9000 },
            new StudentV5 { Id = 203, Name = "Rohit", City = "Hyderabad", Course = "DotNet", Fee = 15000 },
            new StudentV5 { Id = 204, Name = "Suman", City = "Bangalore", Course = "Java", Fee = 7000 }
        };

        // ============================
        // GET: Get all students
        // ============================
        [HttpGet]
        public IActionResult GetAllStudents() => Ok(_students);

        // ============================
        // GET: Get student by ID
        // ============================
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            return student == null ? NotFound("Student not found.") : Ok(student);
        }

        // ============================
        // POST: Register new student
        // ============================
        [HttpPost("RegisterStudent")]
        public IActionResult RegisterStudent([FromBody] StudentV5RegisterDTO dto)
        {
            if (dto == null) return BadRequest("Student data missing.");

            var newStudent = new StudentV5
            {
                Id = _students.Max(s => s.Id) + 1,
                Name = dto.Name,
                City = dto.City,
                Course = dto.Course,
                Fee = dto.Fee
            };

            _students.Add(newStudent);

            var response = new StudentV5RegisterResponseDTO
            {
                StudentId = newStudent.Id,
                StudentName = newStudent.Name
            };

            return CreatedAtAction(nameof(GetStudentById), new { id = newStudent.Id }, response);
        }

        // ============================
        // POST: Search students
        // ============================
        [HttpPost("SearchStudents")]
        public IActionResult SearchStudents([FromBody] StudentV5SearchDTO search)
        {
            if (search == null) return BadRequest("Search data missing.");

            var results = _students
                .Where(s =>
                    s.Name.Equals(search.Name, StringComparison.OrdinalIgnoreCase) &&
                    s.City.Equals(search.City, StringComparison.OrdinalIgnoreCase) &&
                    s.Fee >= search.MinFee)
                .ToList();

            return results.Any() ? Ok(results) : NotFound("No matching students found.");
        }

        // ============================
        // PUT: Update student
        // ============================
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] StudentV5RegisterDTO dto)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound("Student not found.");

            student.Name = dto.Name;
            student.City = dto.City;
            student.Course = dto.Course;
            student.Fee = dto.Fee;

            return Ok(student);
        }

        // ============================
        // DELETE: Remove student
        // ============================
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound("Student not found.");

            _students.Remove(student);
            return NoContent();
        }

        // ============================
        // INTERNAL MODEL
        // ============================
        public class StudentV5
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string City { get; set; }
            public string Course { get; set; }
            public double Fee { get; set; }
        }

        // ============================
        // DTOs
        // ============================

        // For Register and Update
        public class StudentV5RegisterDTO
        {
            public string Name { get; set; }
            public string City { get; set; }
            public string Course { get; set; }
            public double Fee { get; set; }
        }

        // For Search
        public class StudentV5SearchDTO
        {
            public string Name { get; set; }
            public string City { get; set; }
            public double MinFee { get; set; }
        }

        // Response after registration
        public class StudentV5RegisterResponseDTO
        {
            public int StudentId { get; set; }
            public string StudentName { get; set; }
        }
    }
}
