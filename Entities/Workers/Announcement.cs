using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class Announcement : AuditableEntity
    {
        public int TeamId { get; set; }
        public Team Team { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string AnnouncementDetails { get; set; }
        public string? Picture { get; set; }
        public DateTime Date { get; set; }
    }
}
