using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IAnnouncementService
    {
        Task<BaseResponse> CreateAnnouncement(CreateAnnouncementDto createAnnouncement);
        Task<BaseResponse> UpdateAnnouncement(UpdateAnnouncementDto updateAnnouncement);
        Task<AnnouncementResponse> GetTeamAnnouncment(int TeamId);
        Task<BaseResponse> DeleteAnnouncement(int Id);
    }
}
