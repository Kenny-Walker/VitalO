using VitalO.Contracts;
using VitalO.Entities.Workers;

namespace VitalO.Entities.Finance
{
    public class Salary : AuditableEntity
    {
        public int? EmployeeId { get; set; }
        public int? PAYEId { get; set; }
        public PAYE PAYE { get; set; }
        public double SalaryAmount { get; set; } 
        public double? PAYETax { get; set; }
        public double? NETpay { get; set; }
    }
}
