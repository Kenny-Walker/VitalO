using VitalO.Contracts;

namespace VitalO.Entities.Finance
{
    public class TaxRate : AuditableEntity
    {
        public DateOnly Date { get; set; }
        public double? CIT { get; set; }
        public double? DL { get; set; }
        public double? VAT { get; set; }
        public double? WHT { get; set; }
        public double? CGT { get; set; }
        public bool isCurrent { get; set; } = false;
    }
}
