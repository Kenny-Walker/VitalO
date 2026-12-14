using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[TaxRate]")]
    [ApiController]
    public class TaxRateController : ControllerBase
    {
        ITaxRateService _TaxRateService;
        public TaxRateController(ITaxRateService TaxRateService)
        {
            _TaxRateService = TaxRateService;
        }

        [HttpPost("AddTaxRate")]
        public async Task<IActionResult> AddTaxRate([FromBody] CreateTaxRateDto createTaxRate)
        {
            var TaxRate = await _TaxRateService.CreateTaxRate(createTaxRate); return Ok(TaxRate);
        }

        [HttpPost("UpdateTaxRate")]
        public async Task<IActionResult> UpdateTaxRate([FromBody] UpdateTaxRateDto updateTaxRate)
        {
            var TaxRate = await _TaxRateService.UpdateTaxRate(updateTaxRate); return Ok(TaxRate);
        }

        [HttpPost("SetCurrentTaxRate")]
        public async Task<IActionResult> SetTaxRate([FromBody] SetTaxRateDto setTaxRate)
        {
            var TaxRate = await _TaxRateService.SetTaxRate(setTaxRate); return Ok(TaxRate);
        }

        [HttpGet("GetTaxRate")]
        public async Task<IActionResult> GetTaxRates()
        {
            var TaxRate = await _TaxRateService.GetTaxRates(); return Ok(TaxRate);
        }
    }
}
