using VitalO.Context;
using VitalO.Entities;
using VitalO.Interface.IRepo;
using Microsoft.EntityFrameworkCore;

namespace VitalO.Implementations.Repo
{
    public class ComplaintRepo : GenericRepo<Complaint>, IComplaintRepo
    {
        public ComplaintRepo(VitalOContext Context) 
        {
            _Context = Context;
        }

        public async Task<IList<Complaint>> GetAllComplaints()
        {
            return await _Context.Complaints.Include(x => x.Customer).ThenInclude(x => x.User).OrderByDescending(x => x.IsDeleted == false).ToListAsync();
        }

        public async Task<Complaint> GetComplaint(int Id)
        {
            return await _Context.Complaints.Include(x => x.Customer).ThenInclude(x => x.User).FirstOrDefaultAsync(x => x.Id == Id && x.IsDeleted == false);
        }

        public async Task<IList<Complaint>> GetComplaintsByUserId(int UserId)
        {
            return await _Context.Complaints.Include(x => x.Customer).ThenInclude(x => x.User).OrderByDescending(x => x.IsDeleted == false && x.UserId == UserId).ToListAsync();
        }
    }
}
