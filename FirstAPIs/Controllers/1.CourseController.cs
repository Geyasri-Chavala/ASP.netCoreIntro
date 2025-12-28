using Microsoft.AspNetCore.Mvc;

namespace ASP.NetCore_intro.Controllers
{
    // =====================================================
    // BASIC COURSE CONTROLLER (Simple GET)
    // Base URL: https://localhost:7127/api/Course
    // =====================================================
    [ApiController]
    [Route("api/Course")]
    public class CourseController : ControllerBase
    {
        // GET: https://localhost:7127/api/Course/Course1
        [HttpGet("Course1")]
        public IActionResult GetCourse1()
        {
            return Ok("DotNet Full Stack");
        }

        // GET: https://localhost:7127/api/Course/Course2
        [HttpGet("Course2")]
        public IActionResult GetCourse2()
        {
            return Ok("JavaScript Basics");
        }
    }

    // =====================================================
    // COURSE V3 – ROUTE PARAMETERS
    // Base URL: https://localhost:7127/api/CourseV3
    // =====================================================
    [ApiController]
    [Route("api/CourseV3")]
    public class CourseV3Controller : ControllerBase
    {
        // GET: https://localhost:7127/api/CourseV3/List
        [HttpGet("List")]
        public async Task<IActionResult> GetCourseList()
        {
            var courses = await GetCourses();
            return courses.Any() ? Ok(courses) : NotFound("NO COURSES FOUND");
        }

        // GET: https://localhost:7127/api/CourseV3/ListByID/1
        [HttpGet("ListByID/{id:int}")]
        public async Task<IActionResult> GetCourseByID(int id)
        {
            var result = (await GetCourses())
                            .Where(c => c.CourseID == id);

            return result.Any() ? Ok(result) : NotFound("NO COURSE FOUND");
        }

        // GET: https://localhost:7127/api/CourseV3/ListByFee/5000
        [HttpGet("ListByFee/{fee:double}")]
        public async Task<IActionResult> GetCourseByFee(double fee)
        {
            var result = (await GetCourses())
                            .Where(c => c.CourseFee <= fee);

            return result.Any() ? Ok(result) : NotFound("NO COURSES FOUND");
        }

        // Shared Dummy Data
        private async Task<List<Course>> GetCourses()
        {
            return await Task.FromResult(CourseData.GetAll());
        }
    }

    // =====================================================
    // COURSE V4 – QUERY PARAMETERS + DTO
    // Base URL: https://localhost:7127/api/CourseV4
    // =====================================================
    [ApiController]
    [Route("api/CourseV4")]
    public class CourseV4Controller : ControllerBase
    {
        // -------------------------------------------------
        // WITHOUT DTO (FULL MODEL)
        // https://localhost:7127/api/CourseV4/GetByCategory?category=Backend
        // -------------------------------------------------
        [HttpGet("GetByCategory")]
        public async Task<IActionResult> GetByCategory([FromQuery] string category)
        {
            var courses = await GetCourses();
            var result = courses.Where(c => c.CourseCategory == category);

            return result.Any() ? Ok(result) : NotFound("NO COURSES FOUND");
        }

        // -------------------------------------------------
        // WITH DTO (LIMITED DATA)
        // https://localhost:7127/api/CourseV4/GetByCategoryWithDTO?category=Backend
        // -------------------------------------------------
        [HttpGet("GetByCategoryWithDTO")]
        public async Task<IActionResult> GetByCategoryWithDTO([FromQuery] string category)
        {
            var result = (await GetCourses())
                .Where(c => c.CourseCategory == category)
                .Select(c => new CourseDTO
                {
                    CourseName = c.CourseName,
                    CourseFee = c.CourseFee
                });

            return result.Any() ? Ok(result) : NotFound("NO COURSES FOUND");
        }

        // -------------------------------------------------
        // MULTIPLE QUERY PARAMS WITH DTO
        // https://localhost:7127/api/CourseV4/GetByNameCategoryFeeWithDTO
        // ?name=DotNet&category=Backend&fee=5000
        // -------------------------------------------------
        [HttpGet("GetByNameCategoryFeeWithDTO")]
        public async Task<IActionResult> GetByNameCategoryFeeWithDTO(
            [FromQuery] string name,
            [FromQuery] string category,
            [FromQuery] double fee)
        {
            var result = (await GetCourses())
                .Where(c =>
                    c.CourseName == name &&
                    c.CourseCategory == category &&
                    c.CourseFee >= fee)
                .Select(c => new CourseDTO
                {
                    CourseName = c.CourseName,
                    CourseFee = c.CourseFee
                });

            return result.Any() ? Ok(result) : NotFound("NO COURSES FOUND");
        }

        private async Task<List<Course>> GetCourses()
        {
            return await Task.FromResult(CourseData.GetAll());
        }
    }

    // =====================================================
    // SHARED DATA SOURCE (ONE PLACE – NO DUPLICATION)
    // =====================================================
    public static class CourseData
    {
        public static List<Course> GetAll()
        {
            return new List<Course>
            {
                new Course { CourseID = 1, CourseName = "DotNet", CourseCategory = "Backend", CourseFee = 6000 },
                new Course { CourseID = 2, CourseName = "Java", CourseCategory = "Backend", CourseFee = 5500 },
                new Course { CourseID = 3, CourseName = "Angular", CourseCategory = "Frontend", CourseFee = 4500 },
                new Course { CourseID = 4, CourseName = "React", CourseCategory = "Frontend", CourseFee = 5000 }
            };
        }
    }

    // =====================================================
    // MODEL (Internal / Database)
    // =====================================================
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string CourseCategory { get; set; }
        public double CourseFee { get; set; }
    }

    // =====================================================
    // DTO (What client sees)
    // =====================================================
    public class CourseDTO
    {
        public string CourseName { get; set; }
        public double CourseFee { get; set; }
    }
}

