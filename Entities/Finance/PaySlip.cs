using VitalO.Contracts;
using VitalO.Entities.Workers;

namespace VitalO.Entities.Finance
{
    public class PaySlip : AuditableEntity
    {
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public Salary Salary { get; set; }
        public bool isPaid { get; set; }
        public DateOnly DatePaid { get; set; }
        public DateOnly DueDate { get; set; }
    }
}
