using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IExpenseService
    {
        Task<BaseResponse> AddExpense(AddExpenseDto addExpense);
        Task<ExpenseResponse> GetExpenses();
        Task<ExpenseResponse> GetStoreExpenses(int StoreId);
        Task<BaseResponse> DeleteExpense(int Id);
    }
}
