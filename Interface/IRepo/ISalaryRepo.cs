using VitalO.Entities.Finance;

namespace VitalO.Interface.IRepo
{
    public interface ISalaryRepo : IGenericRepo<Salary>
    {
        Task<IList<Salary>> GetSalaries();
        Task<Salary> GetSalary(int EmployeeId);
    }
}
