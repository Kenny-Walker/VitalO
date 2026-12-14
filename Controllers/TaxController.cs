using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Tax]")]
    [ApiController]
    public class TaxController : ControllerBase
    {
        ITaxService _TaxService;
        public TaxController(ITaxService TaxService)
        {
            _TaxService = TaxService;
        }

        [HttpGet("GetTax")]
        public async Task<IActionResult> GetTaxs()
        {
            var Tax = await _TaxService.GetTaxes(); return Ok(Tax);
        }
    }
}
