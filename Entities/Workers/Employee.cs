using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Finance;
using VitalO.Entities.Identity;

namespace VitalO.Entities.Workers
{
    public class Employee : AuditableEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int? StoreId { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public DateOnly EmployedOn { get; set; } = new DateOnly();
        public Salary Salary { get; set; }
        public bool isFired { get; set; } = false;
        public DateOnly? TeminationDate { get; set; }
        public int? EmployeeAccountId { get; set; }
        public EmployeeAccount EmployeeAccount { get; set; }
    }
}
