using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeV1Controller : ControllerBase
    {
        public EmployeeV1Controller()
        {
        }

        // GET: https://localhost:7127/api/EmployeeV1/GetEmployee1
        [HttpGet]
        [Route("GetEmployee1")]
        public async Task<IActionResult> GetEmployee1()
        {
            await Task.Delay(3000); // simulate DB delay

            string employeeName = "Geya";

            if (employeeName == null)
            {
                return NotFound("Employee not found");
            }

            return Ok(employeeName);
        }
    }
}

