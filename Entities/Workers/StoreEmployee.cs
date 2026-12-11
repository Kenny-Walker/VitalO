using VitalO.Contracts;

namespace VitalO.Entities.Workers
{
    public class StoreEmployee : AuditableEntity
    {
        public int StoreId { get; set; }
        public Store Store { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
