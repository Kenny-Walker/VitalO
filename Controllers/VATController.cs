using Microsoft.AspNetCore.Mvc;
using VitalO.Implementations.Service;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[VAT]")]
    [ApiController]
    public class VATController : ControllerBase
    {
        IVATService _vatService;
        public VATController(IVATService vatService)
        {
            _vatService = vatService;
        }

        [HttpPost("AddVATRate")]
        public async Task<IActionResult> AddVAT([FromBody] CreateVATDto createVAT)
        {
            var vat = await _vatService.CreateVAT(createVAT); return Ok(vat);
        }

        [HttpDelete("DeleteVATRate")]
        public async Task<IActionResult> DeleteVAT(int id)
        {
            var vat = await _vatService.DeleteVAT(id); return Ok(vat);
        }
    }
}
