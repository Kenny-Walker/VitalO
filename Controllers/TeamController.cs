using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Team]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        ITeamService _TeamService;
        public TeamController(ITeamService TeamService)
        {
            _TeamService = TeamService;
        }

        [HttpPost("CreateTeam")]
        public async Task<IActionResult> CreateTeam([FromBody] CreateTeamDto createTeam)
        {
            var Team = await _TeamService.CreateTeam(createTeam); return Ok(Team);
        }

        [HttpPost("UpdateTeam")]
        public async Task<IActionResult> UpdateTeam([FromBody] UpdateTeamDto updateTeam)
        {
            var Team = await _TeamService.UpdateTeam(updateTeam); return Ok(Team);
        }

        [HttpPost("AddTeamMember")]
        public async Task<IActionResult> AddTeamMember([FromBody] AddEmployeeTeamDto addMember)
        {
            var Team = await _TeamService.AddEmployeeTeam(addMember); return Ok(Team);
        }

        [HttpGet("GetTeam")]
        public async Task<IActionResult> GetTeams()
        {
            var Team = await _TeamService.GetTeams(); return Ok(Team);
        }

        [HttpDelete("DeleteTeam")]
        public async Task<IActionResult> DeleteTeam(int Id)
        {
            var Team = await _TeamService.DeleteTeam(Id); return Ok(Team);
        }

    }
}
