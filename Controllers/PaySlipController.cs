using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[PaySlip]")]
    [ApiController]
    public class PaySlipController : ControllerBase
    {
        IPaySlipService _PaySlipService;
        public PaySlipController(IPaySlipService PaySlipService)
        {
            _PaySlipService = PaySlipService;
        }

        [HttpGet("GetPaySlips")]
        public async Task<IActionResult> GetPaySlip()
        {
            var PaySlip = await _PaySlipService.GetAllPaySlips(); return Ok(PaySlip);
        }

        [HttpGet("GetEmployeePaySlip")]
        public async Task<IActionResult> EmployeePaySlip(int EmployeeId)
        {
            var PaySlip = await _PaySlipService.GetEmployeePaySlips(EmployeeId); return Ok(PaySlip);
        }
    }
}
