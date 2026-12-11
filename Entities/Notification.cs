using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class Notification : AuditableEntity
    {
        public int? UserId { get; set; }
        public User User { get; set; }
        public int EntityId { get; set; }
        public EntityType Entity { get; set; }
        public string Details { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool? isViewed { get; set; } = false;
    }
}
