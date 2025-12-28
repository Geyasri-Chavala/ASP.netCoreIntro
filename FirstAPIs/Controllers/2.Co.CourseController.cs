using Microsoft.AspNetCore.Mvc;

namespace ASP.NetCore_intro.Controllers
{
    [ApiController]
    [Route("api/StudentV5")]
    public class StudentV5Controller : ControllerBase
    {
        public StudentV5Controller() { }

        // =====================================================
        // POST – SEARCH STUDENTS USING REQUEST BODY
        // =====================================================
        // POST https://localhost:7127/api/StudentV5/SearchStudents
        [HttpPost("SearchStudents")]
        public async Task<IActionResult> SearchStudents([FromBody] StudentSearchDTO searchDTO)
        {
            if (searchDTO == null)
                return BadRequest("Search data is missing");

            var students = await LoadStudents();

            var result = students.Where(s =>
                s.Name == searchDTO.StudentName &&
                s.City == searchDTO.City &&
                s.Fee >= searchDTO.MinFee);

            return result.Any()
                ? Ok(result)
                : NotFound("No matching students found");
        }

        // =====================================================
        // POST – REGISTER NEW STUDENT
        // =====================================================
        // POST https://localhost:7127/api/StudentV5/RegisterStudent
        [HttpPost("RegisterStudent")]
        public async Task<IActionResult> RegisterStudent([FromBody] StudentSearchDTO dto)
        {
            if (dto == null)
                return BadRequest("Student data missing");

            await Task.Delay(400); // simulate DB save

            var response = new StudentRegisterResponseDTO
            {
                StudentId = new Random().Next(200, 999),
                StudentName = dto.StudentName
            };

            return Created(
                "https://localhost:7127/api/StudentV5/RegisterStudent",
                response);
        }

        // =====================================================
        // FAKE DATA SOURCE
        // =====================================================
        private async Task<List<StudentEntity>> LoadStudents()
        {
            await Task.Delay(300);

            return new List<StudentEntity>
            {
                new StudentEntity { Id = 201, Name = "Arjun", City = "Bangalore", Course = "React",   Fee = 8000 },
                new StudentEntity { Id = 202, Name = "Meena", City = "Chennai",  Course = "Angular", Fee = 9000 },
                new StudentEntity { Id = 203, Name = "Rohit", City = "Hyderabad",Course = "DotNet",  Fee = 15000 },
                new StudentEntity { Id = 204, Name = "Suman", City = "Bangalore",Course = "Java",    Fee = 7000 }
            };
        }

        // =====================================================
        // ENTITY (INTERNAL MODEL)
        // =====================================================
        public class StudentEntity
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string City { get; set; }
            public string Course { get; set; }
            public double Fee { get; set; }
        }

        // =====================================================
        // DTO – REQUEST
        // =====================================================
        public class StudentSearchDTO
        {
            public string StudentName { get; set; }
            public string City { get; set; }
            public double MinFee { get; set; }
        }

        // =====================================================
        // DTO – RESPONSE
        // =====================================================
        public class StudentRegisterResponseDTO
        {
            public int StudentId { get; set; }
            public string StudentName { get; set; }
        }
    }
}
