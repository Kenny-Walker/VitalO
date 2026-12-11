using VitalO.Entities.Finance;

namespace VitalO.Models.DTOs
{
    public class FileTaxDto
    {
        public string Quarter { get; set; }
        public double? CapitalIncomeTax { get; set; }
        public double? DevelopmentLevy { get; set; }
        public double? ValueAddedTax { get; set; }
        public double? WithholdingTax { get; set; }
        public double? CapitalGainsTax { get; set; }
        public double? TaxAmount { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndState { get; set; }
    }

    public class GetTaxDto
    {
        public int Id { get; set; }
        public GetTaxRateDto TaxRates { get; set; }
        public List<GetIncomeDto> Income { get; set; }
        public List<GetExpenseDto> Expenses { get; set; }
        public string Quarter { get; set; }
        public double? CapitalIncomeTax { get; set; }
        public double? DevelopmentLevy { get; set; }
        public double? ValueAddedTax { get; set; }
        public double? WithholdingTax { get; set; }
        public double? CapitalGainsTax { get; set; }
        public double? TaxAmount { get; set; }
        public double? IncomeAmount { get; set; }
        public double? ExpenseAmount { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
    public class TaxResponse : BaseResponse
    {
        public List<GetTaxDto> Data { get; set; } = new List<GetTaxDto>();
    }
}
