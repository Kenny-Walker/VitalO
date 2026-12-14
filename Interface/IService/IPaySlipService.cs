using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IPaySlipService
    {
        Task<BaseResponse> CreatePaySlips();
        Task<PaySlipResponse> GetEmployeePaySlips(int EmployeeId);
        Task<PaySlipResponse> GetAllPaySlips();
    }
}
