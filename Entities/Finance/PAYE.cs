using VitalO.Contracts;
using VitalO.Entities.Enums;

namespace VitalO.Entities.Finance
{
    public class PAYE : AuditableEntity
    {
        public EmployeeType EmployeeType { get; set; }
        public double PAYERate { get; set; }
    }
}
