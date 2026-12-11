using VitalO.Entities.Workers;

namespace VitalO.Interface.IRepo
{
    public interface IAnnouncementRepo : IGenericRepo<Announcement>
    {
        Task<Announcement> GetAnnouncement(int Id);
        Task<IList<Announcement>> GetTeamAnnouncements(int TeamId);
    }
}
