using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IComplaintService
    {
        Task<BaseResponse> FileComplaint(FileComplaintDto fileComplaint);
        Task<ComplaintResponse> GetAllComplaints();
        Task<ComplaintResponse> GetComplaintsByUserId(int userId);
        Task<BaseResponse> ResolveComplaint(ResolveComplaintDto resolveComplaint);
        Task<BaseResponse> CancelComplaint(int Id);
    }
}
