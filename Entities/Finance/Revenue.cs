using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class Revenue : AuditableEntity
    {
        public List<Income>? Incomes { get; set; }
        public List<Expense>? Expenses { get; set; }
        public DateOnly Date { get; set; }
        public double MonthlyRevenue { get; set; }
        public double YearlyRevenue { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Quarter { get; set; }
    }
}
