using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface IComplaintRepo : IGenericRepo<Complaint>
    {
        Task<Complaint> GetComplaint(int Id);
        Task<IList<Complaint>> GetComplaintsByUserId(int UserId);
        Task<IList<Complaint>> GetAllComplaints();
    }
}
