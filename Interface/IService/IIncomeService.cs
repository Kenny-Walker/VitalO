using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IIncomeService
    {
        Task<IncomeResponse> GetIncomes();
        Task<IncomeResponse> GetStoreIncome(int StoreId);
    }
}
