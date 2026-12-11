using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Entities
{
    public class TransactionVAT : AuditableEntity
    {
        public DateOnly Date { get; set; }
        public int VATId { get; set; }
        public VAT VAT { get; set; }
        public bool isCurrent { get; set; } = false;
    }
}
