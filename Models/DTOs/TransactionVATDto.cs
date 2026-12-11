using VitalO.Contracts;
using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class SetTransactionVATDto
    {
        public int VATId { get; set; }
        public bool isCurrent { get; set; }
    }
    public class GetTransactionVATDto
    {
        public int Id { get; set; }
        public int VATId { get; set; }
        public GetVATDto VAT { get; set; }
        public DateOnly Date { get; set; }
        public bool isCurrent { get; set; }
    }
    public class TransactionVATResponse : BaseResponse
    {
        public List<GetTransactionVATDto> Data { get; set; } = new List<GetTransactionVATDto>();
    }
}
