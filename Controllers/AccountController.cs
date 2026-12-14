using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
           _accountService = accountService;
        }

        [HttpPost("AddAccount")]
        public async Task<IActionResult> AddAccount([FromForm] CreateAccountDto createAccount)
        {
            var Account = await _accountService.AddAccount(createAccount); return Ok(Account);
        }

        [HttpPost("UpdateAccount")]
        public async Task<IActionResult> UpdateAccount([FromForm] UpdateAccountDto updateAccount)
        {
            var Account = await _accountService.UpdateAccount(updateAccount); return Ok(Account);
        }

        [HttpGet("GetAccounts")]
        public async Task<IActionResult> GetAccounts()
        {
            var Account = await _accountService.GetAccounts(); return Ok(Account);
        }
    }
}
