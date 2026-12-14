using Microsoft.AspNetCore.Mvc;
using VitalO.Implementations.Service;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Expense]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        IExpenseService _expenseService;
        public ExpenseController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpPost("AddExpense")]
        public async Task<IActionResult> AddExpense([FromBody] AddExpenseDto addExpense)
        {
            var expense = await _expenseService.AddExpense(addExpense); return Ok(expense);
        }

        [HttpGet("GetExpenses")]
        public async Task<IActionResult> GetExpenses()
        {
            var expense = await _expenseService.GetExpenses(); return Ok(expense);
        }

        [HttpGet("GetStoreExpenses")]
        public async Task<IActionResult> GetStoreExpenses(int StoreId)
        {
            var expense = await _expenseService.GetStoreExpenses(StoreId); return Ok(expense);
        }

        [HttpDelete("DeleteExpense")]
        public async Task<IActionResult> DeleteExpense(int Id)
        {
            var expense = await _expenseService.DeleteExpense(Id); return Ok(expense);
        }
    }
}
