using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class SalaryRepo : GenericRepo<Salary>, ISalaryRepo
    {
        public SalaryRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<Salary>> GetSalaries()
        {
            return await _Context.Salaries.Include(x => x.PAYE).ToListAsync();
        }

        public async Task<Salary> GetSalary(int EmployeeId)
        {
            return await _Context.Salaries.Include(x => x.PAYE).FirstOrDefaultAsync(x => x.EmployeeId == EmployeeId);
        }
    }
}
