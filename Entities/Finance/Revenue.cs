using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class Revenue : AuditableEntity
    {
        public DateOnly Date { get; set; }
        public double MonthlyRevenue { get; set; }
        public double YearlyRevenue { get; set; }
    }
}
