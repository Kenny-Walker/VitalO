using Microsoft.AspNetCore.Mvc;
using VitalO.Implementations.Service;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Team]")]
    [ApiController]
    public class EmployeeTeamController : ControllerBase
    {
        IEmployeeTeamService _EmployeeTeamService;
        public EmployeeTeamController(IEmployeeTeamService employeeTeamService)
        {
            _EmployeeTeamService = employeeTeamService;
        }

        [HttpGet("GetTeams")]
        public async Task<IActionResult> GetEmployeeTeams(int EmployeeId)
        {
            var team = await _EmployeeTeamService.GetEmployeeTeams(EmployeeId); return Ok(team);
        }
    }
}
