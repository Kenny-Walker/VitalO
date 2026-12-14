using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[PAYE]")]
    [ApiController]
    public class PAYEController : ControllerBase
    {
        IPAYEService _PAYEService;
        public PAYEController(IPAYEService PAYEService)
        {
            _PAYEService = PAYEService;
        }

        [HttpPost("AddPAYERate")]
        public async Task<IActionResult> AddPAYE([FromBody] CreatePAYEDto createPAYE)
        {
            var PAYE = await _PAYEService.AddPAYE(createPAYE); return Ok(PAYE);
        }

        [HttpPost("UpdatePAYE")]
        public async Task<IActionResult> UpdatePAYE([FromBody] UpdatePAYEDto updatePAYE)
        {
            var PAYE = await _PAYEService.UpdatePAYE(updatePAYE); return Ok(PAYE);
        }

        [HttpGet("GetPAYE")]
        public async Task<IActionResult> GetPAYE()
        {
            var PAYE = await _PAYEService.GetPAYE(); return Ok(PAYE);
        }

        [HttpDelete("DeletePAYE")]
        public async Task<IActionResult> DeletePAYE(int Id)
        {
            var PAYE = await _PAYEService.DeletePAYE(Id); return Ok(PAYE);
        }
    }
}
