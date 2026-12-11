using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class Token : AuditableEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public string TokenKey { get; set; }
        public TokenFunction TokenFunction { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTIme { get; set;}
        public TokenPass Key { get; set; }
    }
}
