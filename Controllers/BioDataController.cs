using Microsoft.AspNetCore.Mvc;
using VitalO.Implementations.Service;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BioDataController : ControllerBase
    {
        IBioDataService _bioDataService;
        public BioDataController(IBioDataService bioDataService)
        {
            _bioDataService = bioDataService;
        }
        [HttpPost("AddBioData")]
        public async Task<IActionResult> AddBioData([FromBody] AddBioData addBioData)
        {
            var bioData = await _bioDataService.AddBioData(addBioData); return Ok(bioData);
        }

        [HttpGet("GetBioData")]
        public async Task<IActionResult> GetTeamAnnouncent(int UserId)
        {
            var bioData = await _bioDataService.GetUserBioData(UserId); return Ok(bioData);
        }
    }
}
