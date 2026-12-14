using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Sale]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        ISaleService _SaleService;
        public SaleController(ISaleService SaleService)
        {
            _SaleService = SaleService;
        }

        [HttpGet("GetSale")]
        public async Task<IActionResult> GetSales()
        {
            var Sale = await _SaleService.GetSales(); return Ok(Sale);
        }
    }
}
