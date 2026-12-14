using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[StoreEmployee]")]
    [ApiController]
    public class StoreEmployeeController : ControllerBase
    {
        IStoreEmployeeService _StoreEmployeeService;
        public StoreEmployeeController(IStoreEmployeeService StoreEmployeeService)
        {
            _StoreEmployeeService = StoreEmployeeService;
        }

        [HttpPost("AddStoreEmployee")]
        public async Task<IActionResult> AddStoreEmployee([FromBody] AssignStoreEmployeeDto addStoreEmployee)
        {
            var StoreEmployee = await _StoreEmployeeService.AddStoreEmployee(addStoreEmployee); return Ok(StoreEmployee);
        }

        [HttpGet("GetStoreEmployee")]
        public async Task<IActionResult> GetStoreEmployees(int StoreId)
        {
            var StoreEmployee = await _StoreEmployeeService.GetStoreEmployees(StoreId); return Ok(StoreEmployee);
        }
    }
}
