using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IAccountService
    {
        Task<BaseResponse> AddAccount(CreateAccountDto createAccount);
        Task<BaseResponse> UpdateAccount(UpdateAccountDto updateAccount);
        Task<AccountResponse> GetAccounts();
    }
    public interface IEmployeeAccountService
    {
        Task<BaseResponse> UpdateAccount(UpdateEmployeeAccountDto updateAccount);
        Task<BaseResponse> GetEmployeeAccount(int EmployeeId);
        Task<EmployeeAccountResponse> GetEmployeeAccounts();
    }
}
