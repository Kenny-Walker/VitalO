using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ICustomerService
    {
        Task<BaseResponse> CreateCustomer(CreateCustomerDto createCustomer);
        Task<BaseResponse> UpdateCustomer(UpdateCustomerDto updateCustomer);
        Task<BaseResponse> DeleteCustomer(int UserId);
        Task<CustomerResponse> GetAllCustomers();
        Task<BaseResponse> GetCustomerByUserId(int UserId);
        Task<BaseResponse> UpdatePassword(string token, UpdateCustomerPasswordDto resetCustomerPassword);
        Task<BaseResponse> VerifyCustomer(string token, int UserId);
    }
}
