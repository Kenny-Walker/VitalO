using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class Metric : AuditableEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public double BMI { get; set; }
        public DateTime Date { get; set; }
    }
}
