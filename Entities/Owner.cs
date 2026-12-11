using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class Owner : AuditableEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
