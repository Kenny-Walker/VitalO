using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Revenue]")]
    [ApiController]
    public class RevenueController : ControllerBase
    {
        IRevenueService _RevenueService;
        public RevenueController(IRevenueService RevenueService)
        {
            _RevenueService = RevenueService;
        }

        [HttpGet("GetRevenue")]
        public async Task<IActionResult> GetRevenues()
        {
            var Revenue = await _RevenueService.GetRevenues(); return Ok(Revenue);
        }
    }
}
