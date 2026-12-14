using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Customer]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        ICustomerService _CustomerService;
        public CustomerController(ICustomerService CustomerService)
        {
            _CustomerService = CustomerService;
        }

        [HttpPost("AddCustomer")]
        public async Task<IActionResult> AddCustomer([FromBody] CreateCustomerDto createCustomer)
        {
            var Customer = await _CustomerService.CreateCustomer(createCustomer); return Ok(Customer);
        }

        [HttpPost("UpdateCustomer")]
        public async Task<IActionResult> UpdateCustomer([FromBody] UpdateCustomerDto updateCustomer)
        {
            var Customer = await _CustomerService.UpdateCustomer(updateCustomer); return Ok(Customer);
        }

        [HttpGet("GetCustomer")]
        public async Task<IActionResult> GetCustomer(int UserId)
        {
            var Customer = await _CustomerService.GetCustomerByUserId(UserId); return Ok(Customer);
        }

        [HttpGet("GetCustomers")]
        public async Task<IActionResult> GetCustomers()
        {
            var Customer = await _CustomerService.GetAllCustomers(); return Ok(Customer);
        }

        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(string token, [FromBody] UpdateCustomerPasswordDto updateCustomer)
        {
            var Customer = await _CustomerService.UpdatePassword(token, updateCustomer); return Ok(Customer);
        }

        [HttpPost("Verify")]
        public async Task<IActionResult> VerifyCustomer(string token, int UserId)
        {
            var Customer = await _CustomerService.VerifyCustomer(token, UserId); return Ok(Customer);
        }

        [HttpDelete("DeleteProfile")]
        public async Task<IActionResult> DeleteProfile(int CustomerId)
        {
            var Customer = await _CustomerService.DeleteCustomer(CustomerId); return Ok(Customer);
        }
    }
}
