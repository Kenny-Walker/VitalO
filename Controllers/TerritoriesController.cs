using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Territories]")]
    [ApiController]
    public class TerritoriesController : ControllerBase
    {
        ITerritoriesService _TerritoriesService;
        public TerritoriesController(ITerritoriesService TerritoriesService)
        {
            _TerritoriesService = TerritoriesService;
        }

        [HttpPost("AssignAdministrator")]
        public async Task<IActionResult> AssignAdministrator([FromBody] AssignAdministratorDto assignAdministrator)
        {
            var admin = await _TerritoriesService.AssignAdministrator(assignAdministrator); return Ok(admin);
        }

        [HttpPost("AssignDirector")]
        public async Task<IActionResult> AssignDirector([FromBody] AssignDirectorDto assignDirector)
        {
            var director = await _TerritoriesService.AssignDirector(assignDirector); return Ok(director);
        }

        [HttpPost("AddRegion")]
        public async Task<IActionResult> AddRegion([FromBody] CreateRegionDto createRegion)
        {
            var Region = await _TerritoriesService.CreateRegion(createRegion); return Ok(Region);
        }

        [HttpPost("UpdateRegion")]
        public async Task<IActionResult> UpdateRegion([FromBody] UpdateRegionDto updateRegion)
        {
            var Region = await _TerritoriesService.UpdateRegion(updateRegion); return Ok(Region);
        }

        [HttpGet("GetRegion")]
        public async Task<IActionResult> GetRegion()
        {
            var Region = await _TerritoriesService.GetRegions(); return Ok(Region);
        }

        [HttpPost("AddState")]
        public async Task<IActionResult> AddState([FromBody] CreateStateDto createState)
        {
            var State = await _TerritoriesService.CreateState(createState); return Ok(State);
        }

        [HttpPost("UpdateState")]
        public async Task<IActionResult> UpdateState([FromBody] UpdateStateDto updateState)
        {
            var State = await _TerritoriesService.UpdateState(updateState); return Ok(State);
        }

        [HttpGet("GetState")]
        public async Task<IActionResult> GetState()
        {
            var State = await _TerritoriesService.GetStates(); return Ok(State);
        }
    }
}
