using VitalO.Entities.Workers;

namespace VitalO.Interface.IRepo
{
    public interface IEmployeeRepo : IGenericRepo<Employee>
    {
        Task<Employee> GetEmployee(int id);
        Task<IList<Employee>> GetAllEmployees();
        Task<Employee> GetEmployeeByUserId(int UserId);
    }
}
