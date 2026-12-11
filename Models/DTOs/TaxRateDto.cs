using VitalO.Contracts;

namespace VitalO.Models.DTOs
{
    public class CreateTaxRateDto
    {
        public DateOnly Date { get; set; }
        public double? CIT { get; set; }
        public double? DL { get; set; }
        public double? VAT { get; set; }
        public double? WHT { get; set; }
        public double? CGT { get; set; }
    }
    public class UpdateTaxRateDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public double? CIT { get; set; }
        public double? DL { get; set; }
        public double? VAT { get; set; }
        public double? WHT { get; set; }
        public double? CGT { get; set; }
    }
    public class SetTaxRateDto
    {
        public int Id { get; set; }
        public bool isCurrent { get; set; }
    }
    public class GetTaxRateDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public double? CIT { get; set; }
        public double? DL { get; set; }
        public double? VAT { get; set; }
        public double? WHT { get; set; }
        public double? CGT { get; set; }
        public bool isCurrent { get; set; }
    }
    public class TaxRateResponse : BaseResponse
    {
        public List<GetTaxRateDto> Data { get; set; } = new List<GetTaxRateDto>();
    }
}
