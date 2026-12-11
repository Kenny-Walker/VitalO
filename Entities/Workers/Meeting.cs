using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class Meeting : AuditableEntity
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string MeetingName { get; set; }
        public string MeetingPurpose { get; set; }
        public string? MeetingLink { get; set; }
        public DateTime Date { get; set; }
    }
}
