using Microsoft.AspNetCore.Mvc;

namespace FirstAPIs.Controllers
{
    public class HospitalPatientv1
    {
        [ApiController]
        [Route("api/[controller]")]
        // Base URL:
        // https://localhost:7127/api/HospitalPatientsV1
        public class HospitalPatientsV1Controller : ControllerBase
        {
            // GET:
            // https://localhost:7127/api/HospitalPatientsV1/GetAllPatients
            [HttpGet("GetAllPatients")]
            public async Task<IActionResult> GetAllPatients()
            {
                PatientRepository repo = new PatientRepository();
                var result = repo.GetPatients();

                await Task.Delay(1000);
                return Ok(result);
            }
        }

        // ============================
        // Repository
        // ============================
        public class PatientRepository
        {
            public List<Patient> GetPatients()
            {
                return new List<Patient>
            {
                new Patient { PatientId = 101, PatientName = "Sita",  Disease = "Fever" },
                new Patient { PatientId = 102, PatientName = "Ram",   Disease = "Viral Fever" }
            };
            }
        }

        // ============================
        // Model
        // ============================
        public class Patient
        {
            public int PatientId { get; set; }
            public required string PatientName { get; set; }
            public required string Disease { get; set; }
        }
    }
}
