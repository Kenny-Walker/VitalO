using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class BioData : AuditableEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int Systolic { get; set; }
        public int Diastolic { get; set; }
        public float OxygenSaturation { get; set; }
        public int HeartRate { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}
