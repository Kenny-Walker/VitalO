using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IPaySlipService
    {
        Task<PaySlipResponse> GetEmployeePaySlips(int EmployeeId);
        Task<PaySlipResponse> GetAllPaySlips();
    }
}
