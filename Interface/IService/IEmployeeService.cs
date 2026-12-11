using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IEmployeeService
    {
        Task<EmployeeResponse> GetAllEmployees();
        Task<BaseResponse> CreateEmployee(CreateEmployeeDto createEmployee);
        Task<BaseResponse> UpdateEmployee(UpdateEmployeeDto updateEmployee);
        Task<BaseResponse> FireEmployee(int Id);
        Task<BaseResponse> GetEmployeeByUserId(int UserId);
        Task<BaseResponse> UpdatePassword(UpdateEmployeePasswordDto resetEmployeePassword);
    }
}
