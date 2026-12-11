using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class EmployeeTeam : AuditableEntity
    {
        public int TeamId { get; set; }
        public Team Team { get; set; }
        public int? UserId { get; set; }
        public Employee Employee { get; set; }
        public int? UserOwnerId { get; set; }
        public Owner Owner { get; set; }
    }
}
