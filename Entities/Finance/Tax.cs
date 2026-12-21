using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class Tax : AuditableEntity
    {
        public string Quarter { get; set; }
        public TaxRate TaxRates { get; set; }
        public List<Income>? Income { get; set; }
        public List<Expense>? Expenses { get; set; }
        public double? IncomeAmount { get; set; }
        public double? ExpenseAmount { get; set; }
        public double? CapitalIncomeTax { get; set; }
        public double? DevelopmentLevy { get; set; }
        public double? ValueAddedTax { get; set; }
        public double? WithholdingTax { get; set; }
        public double? CapitalGainsTax { get; set; }
        public double? TaxAmount { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
