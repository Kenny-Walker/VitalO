using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[EmployeeAccount]")]
    [ApiController]
    public class EmployeeAccountController : ControllerBase
    {
        IEmployeeAccountService _EmployeeAccountService;
        public EmployeeAccountController(IEmployeeAccountService EmployeeAccountService)
        {
            _EmployeeAccountService = EmployeeAccountService;
        }

        [HttpPost("UpdateEmployeeAccount")]
        public async Task<IActionResult> SendEmployeeAccount([FromBody] UpdateEmployeeAccountDto updateEmployeeAccount)
        {
            var EmployeeAccount = await _EmployeeAccountService.UpdateAccount(updateEmployeeAccount); return Ok(EmployeeAccount);
        }

        [HttpGet("GetEmployeeAccounts")]
        public async Task<IActionResult> GetEmployeeAccounts()
        {
            var EmployeeAccount = await _EmployeeAccountService.GetEmployeeAccounts(); return Ok(EmployeeAccount);
        }

        [HttpGet("GetEmployeeAccount")]
        public async Task<IActionResult> GetEmployeeAccount(int EmployeeId)
        {
            var EmployeeAccount = await _EmployeeAccountService.GetEmployeeAccount(EmployeeId); return Ok(EmployeeAccount);
        }
    }
}
