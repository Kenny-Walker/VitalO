using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Salary]")]
    [ApiController]
    public class SalaryController : ControllerBase
    {
        ISalaryService _SalaryService;
        public SalaryController(ISalaryService SalaryService)
        {
            _SalaryService = SalaryService;
        }

        [HttpPost("AddSalary")]
        public async Task<IActionResult> AddSalary([FromBody] AddSalaryDto addSalary)
        {
            var Salary = await _SalaryService.AddSalary(addSalary); return Ok(Salary);
        }

        [HttpPost("UpdateSalary")]
        public async Task<IActionResult> UpdateSalary([FromBody] UpdateSalaryDto updateSalary)
        {
            var Salary = await _SalaryService.UpdateSalary(updateSalary); return Ok(Salary);
        }
    }
}
