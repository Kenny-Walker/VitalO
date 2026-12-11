using VitalO.Entities;
using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateTransactionDto
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public double VATRate { get; set; }
        public double Price { get; set; }
        public double TransactionFee { get; set; }
        public DateTime PurchaseDate { get; set; }
        public bool PaymentStatus { get; set; }
        public string ReferenceNo { get; set; }
    }
    public class GetTransactionDto
    {
        public int Id { get; set; }
        public int? OrderId { get; set; }
        public GetOrderDto Order { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public double VATRate { get; set; }
        public double Price { get; set; }
        public double TransactionFee { get; set; }
        public DateTime PurchaseDate { get; set; }
        public bool PaymentStatus { get; set; }
        public string ReferenceNo { get; set; }
    }
    public class TransactionResponse : BaseResponse
    {
        public List<GetTransactionDto> Data { get; set; } = new List<GetTransactionDto>();
    }
    public class SingleTransactionResponse : BaseResponse
    {
        public GetTransactionDto Data { get; set; } = new GetTransactionDto();
    }
}
