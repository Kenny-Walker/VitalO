using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class VAT : AuditableEntity
    {
        public double Rate { get; set; }
    }
}
