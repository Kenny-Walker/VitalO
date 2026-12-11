using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface ISalaryService
    {
        Task<BaseResponse> AddSalary(AddSalaryDto addSalary);
        Task<BaseResponse> UpdateSalary(UpdateSalaryDto updateSalary);
    }
}
