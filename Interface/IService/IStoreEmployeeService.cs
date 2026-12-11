using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IStoreEmployeeService
    {
        Task<StoreEmployeeResponse> GetStoreEmployees(int StoreId);
        Task<BaseResponse> AddStoreEmployee(AssignStoreEmployeeDto assignEmployee);

    }
}
