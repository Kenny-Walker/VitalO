using VitalO.Context;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;
using VitalO.Entities.Workers;

namespace VitalO.Implementations.Repo
{
    public class EmployeeRepo : GenericRepo<Employee>, IEmployeeRepo
    {
        public EmployeeRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<Employee> GetEmployee(int id)
        {
            return await _Context.Employees.Include(Employee => Employee.User).FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == false);
        }
        public async Task<Employee> GetEmployeeByUserId(int UserId)
        {
            return await _Context.Employees.Include(Employee => Employee.User).FirstOrDefaultAsync(x => x.UserId == UserId && x.IsDeleted == false);
        }
        public async Task<IList<Employee>> GetAllEmployees()
        {
            return await _Context.Employees.Include(Employee => Employee.User).Where(x => x.IsDeleted == false).ToListAsync();
        }
    }
}
