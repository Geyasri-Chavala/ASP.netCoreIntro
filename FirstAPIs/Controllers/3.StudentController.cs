using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ASP.NetCore_intro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // Base URL: https://localhost:7127/api/Geya
    public class GeyaController : ControllerBase
    {
        public GeyaController() { }

        // =====================================================
        // GET ALL STUDENTS
        // Method : GET
        // URL    : https://localhost:7127/api/Geya
        // =====================================================
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var students = new List<object>
            {
                new { Id = 1, Name = "Geya", Age = 20 },
                new { Id = 2, Name = "Geyasri Chavala", Age = 22 }
            };

            return Ok(students);
        }

        // =====================================================
        // GET STUDENT BY ID
        // Method : GET
        // URL    : https://localhost:7127/api/Geya/{id}
        // =====================================================
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = new
            {
                Id = id,
                Name = id == 2 ? "Geyasri Chavala" : "Geya",
                Age = 22
            };

            return Ok(student);
        }

        // =====================================================
        // SEARCH STUDENTS
        // Method : POST
        // URL    : https://localhost:7127/api/Geya/search
        // =====================================================
        [HttpPost("search")]
        public IActionResult SearchStudents([FromBody] object searchCriteria)
        {
            var result = new List<object>
            {
                new { Id = 2, Name = "Geyasri Chavala", Age = 22 }
            };

            return Ok(result);
        }

        // =====================================================
        // ADD STUDENT (FULL DATA)
        // Method : POST
        // URL    : https://localhost:7127/api/Geya
        // =====================================================
        [HttpPost]
        public IActionResult AddStudent([FromBody] object student)
        {
            var createdStudent = new
            {
                Id = 3,
                Name = "Geya",
                Age = 23
            };

            return CreatedAtAction(nameof(GetStudentById), new { id = 3 }, createdStudent);
        }

        // =====================================================
        // UPDATE STUDENT (FULL UPDATE)
        // Method : PUT
        // URL    : https://localhost:7127/api/Geya/{id}
        // =====================================================
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] object student)
        {
            return Ok(new
            {
                Message = "Student fully updated (PUT)",
                StudentId = id
            });
        }

        // =====================================================
        // UPDATE STUDENT (PARTIAL UPDATE)
        // Method : PATCH
        // URL    : https://localhost:7127/api/Geya/{id}
        // Example Body: { "Age": 23 }
        // =====================================================
        [HttpPatch("{id}")]
        public IActionResult PatchStudent(int id, [FromBody] object patchData)
        {
            return Ok(new
            {
                Message = "Student partially updated (PATCH)",
                StudentId = id
            });
        }

        // =====================================================
        // DELETE STUDENT
        // Method : DELETE
        // URL    : https://localhost:7127/api/Geya/{id}
        // =====================================================
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            return Ok(new
            {
                Message = "Student deleted successfully",
                StudentId = id
            });
        }
    }
}

