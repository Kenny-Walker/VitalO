using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IMeetingService
    {
        Task<BaseResponse> CreateMeeting(CreateMeetingDto createMeeting);
        Task<BaseResponse> UpdateMeeting(UpdateMeetingDto updateMeeting);
        Task<MeetingResponse> GetTeamMeeting(int TeamId);
        Task<BaseResponse> CancelMeeting(int Id);
    }
}
