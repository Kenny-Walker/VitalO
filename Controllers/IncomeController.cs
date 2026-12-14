using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Income]")]
    [ApiController]
    public class IncomeController : ControllerBase
    {
        IIncomeService _incomeService;
        public IncomeController(IIncomeService incomeService)
        {
            _incomeService = incomeService;
        }

        [HttpGet("GetIncomes")]
        public async Task<IActionResult> GetIncomes()
        {
            var Income = await _incomeService.GetIncomes(); return Ok(Income);
        }

        [HttpGet("GetStoreIncome")]
        public async Task<IActionResult> GetStoreIncomes(int StoreId)
        {
            var Income = await _incomeService.GetStoreIncome(StoreId); return Ok(Income);
        }
    }
}
