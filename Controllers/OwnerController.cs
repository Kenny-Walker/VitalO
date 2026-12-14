using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Owner]")]
    [ApiController]
    public class OwnerController : ControllerBase
    {
        IOwnerService _OwnerService;
        public OwnerController(IOwnerService OwnerService)
        {
            _OwnerService = OwnerService;
        }

        [HttpPost("AddOwner")]
        public async Task<IActionResult> AddOwner([FromBody] CreateOwnerDto createOwner)
        {
            var Owner = await _OwnerService.CreateOwner(createOwner); return Ok(Owner);
        }

        [HttpPost("UpdateOwner")]
        public async Task<IActionResult> UpdateOwner([FromBody] UpdateOwnerDto updateOwner)
        {
            var Owner = await _OwnerService.UpdateOwner(updateOwner); return Ok(Owner);
        }

        [HttpGet("GetOwner")]
        public async Task<IActionResult> GetOwner(int UserId)
        {
            var Owner = await _OwnerService.GetOwnerByUserId(UserId); return Ok(Owner);
        }

        [HttpGet("GetOwners")]
        public async Task<IActionResult> GetOwners()
        {
            var Owner = await _OwnerService.GetAllOwners(); return Ok(Owner);
        }

        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdateOwnerPasswordDto updateOwner)
        {
            var Owner = await _OwnerService.UpdatePassword(updateOwner); return Ok(Owner);
        }

        [HttpDelete("DeleteProfile")]
        public async Task<IActionResult> DeleteProfile(int OwnerId)
        {
            var Owner = await _OwnerService.DeleteOwner(OwnerId); return Ok(Owner);
        }
    }
}
