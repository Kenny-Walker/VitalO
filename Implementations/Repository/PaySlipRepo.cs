using Microsoft.EntityFrameworkCore;
using VitalO.Context;
using VitalO.Entities.Finance;
using VitalO.Entities.Workers;
using VitalO.Implementations.Repo;
using VitalO.Interface.IRepo;

namespace VitalO.Implementations.Repository
{
    public class PaySlipRepo : GenericRepo<PaySlip>, IPaySlipRepo
    {
        public PaySlipRepo(VitalOContext Context)
        {
            _Context = Context;
        }

        public async Task<IList<PaySlip>> GetEmployeePaySlip(int EmployeeId)
        {
            return await _Context.PaySlips.Include(d => d.Employee).Include(x => x.Salary).OrderByDescending(i => i.EmployeeId == EmployeeId).ToListAsync();
        }

        public async Task<IList<PaySlip>> GetPaySlips()
        {
            return await _Context.PaySlips.Include(d => d.Employee).Include(x => x.Salary).ToListAsync();
        }
    }
}
