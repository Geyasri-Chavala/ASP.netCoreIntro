using Microsoft.AspNetCore.Mvc;

namespace FirstAPIs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // endpoint
    // https://localhost:7127/api/HospitalPatientsV2
    // https://localhost:7127/api/HospitalPatientsV2/GetAllPatientsV2
    public class HospitalPatientsV2Controller : ControllerBase
    {
        // AddScoped , AddSingleton , AddTransient

        private readonly IPatientRepository _patientRepo;

        public HospitalPatientsV2Controller(IPatientRepository repo)
        {
            _patientRepo = repo;
        }

        //---------------------------------------------

        [HttpGet("GetAllPatientsV2")]
        public async Task<IActionResult> GetAllPatientsV2()
        {
            var result = _patientRepo.GetPatients();
            await Task.Delay(1000);
            return Ok(result);
        }
    }

    // ============================
    // Interface
    // ============================
    public interface IPatientRepository
    {
        List<HospitalPatientV2> GetPatients();
    }

    // ============================
    // In-Memory Repository
    // ============================
    public class InMemoryPatientRepository : IPatientRepository
    {
        public List<HospitalPatientV2> GetPatients()
        {
            return new List<HospitalPatientV2>
            {
                new HospitalPatientV2
                {
                    PatientId = 101,
                    PatientName = "Sita",
                    Disease = "Fever",
                    BillAmount = 25000
                },
                new HospitalPatientV2
                {
                    PatientId = 102,
                    PatientName = "Ram",
                    Disease = "Viral Fever",
                    BillAmount = 85000
                }
            };
        }
    }

    // ============================
    // Model
    // ============================
    public class HospitalPatientV2
    {
        public int PatientId { get; set; }
        public required string PatientName { get; set; }
        public required string Disease { get; set; }
        public double BillAmount { get; set; }
    }
}
