using Microsoft.AspNetCore.Mvc;
using VitalO.Implementations.Service;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Employee]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        IEmployeeService _EmployeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _EmployeeService = employeeService;
        }

        [HttpPost("CreateEmployee")]
        public async Task<IActionResult> SendEmployee([FromBody] CreateEmployeeDto createEmployee)
        {
            var Employee = await _EmployeeService.CreateEmployee(createEmployee); return Ok(Employee);
        }

        [HttpPost("UpdateEmployee")]
        public async Task<IActionResult> SendEmployee([FromBody] UpdateEmployeeDto updateEmployee)
        {
            var Employee = await _EmployeeService.UpdateEmployee(updateEmployee); return Ok(Employee);
        }

        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdateEmployeePasswordDto updateEmployeePassword)
        {
            var Employee = await _EmployeeService.UpdatePassword(updateEmployeePassword); return Ok(Employee);
        }

        [HttpGet("GetEmployees")]
        public async Task<IActionResult> GetEmployees()
        {
            var Employee = await _EmployeeService.GetAllEmployees(); return Ok(Employee);
        }

        [HttpGet("GetEmployee")]
        public async Task<IActionResult> GetEmployees(int UserId)
        {
            var Employee = await _EmployeeService.GetEmployeeByUserId(UserId); return Ok(Employee);
        }

        [HttpDelete("FireEmployee")]
        public async Task<IActionResult> FireEmployee(int Id)
        {
            var Employee = await _EmployeeService.FireEmployee(Id); return Ok(Employee);
        }
    }
}
