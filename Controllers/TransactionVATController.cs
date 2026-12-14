using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[TransactionVAT]")]
    [ApiController]
    public class TransactionVATController : ControllerBase
    {
        ITransactionVATService _vatService;
        public TransactionVATController(ITransactionVATService vatService)
        {
            _vatService = vatService;
        }

        [HttpPost("SetTransactionVAT")]
        public async Task<IActionResult> AddVAT([FromBody] SetTransactionVATDto setTransactionVAT)
        {
            var vat = await _vatService.SetTransactionVAT(setTransactionVAT); return Ok(vat);
        }

        [HttpGet("GetTranstionVAT")]
        public async Task<IActionResult> GetTransactionVAT(int id)
        {
            var vat = await _vatService.GetTransactionVATs(); return Ok(vat);
        }
    }
}
