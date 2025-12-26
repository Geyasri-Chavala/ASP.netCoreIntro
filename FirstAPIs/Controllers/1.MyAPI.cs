// https://localhost:7127/api/EmployeeV2

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmployeeV2Controller
{
    public EmployeeV2Controller()
    {
    }

    // GET: https://localhost:7127/api/EmployeeV2/GetEmployee1
    [HttpGet]
    [Route("GetEmployee1")]
    public string GetEmployeeName_1()
    {
        return "Geyasri";
    }

    // GET: https://localhost:7127/api/EmployeeV2/GetEmployee2
    [HttpGet]
    [Route("GetEmployee2")]
    public string GetEmployeeName_2()
    {
        return "Geyasri Chavala";
    }
}
