using VitalO.Entities.Workers;

namespace VitalO.Interface.IRepo
{
    public interface IMeetingRepo : IGenericRepo<Meeting>
    {
        Task<Meeting> GetMeeting(int Id);
        Task<IList<Meeting>> GetMeetings(int TeamId);
    }
}
