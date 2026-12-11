using VitalO.Contracts;
using VitalO.Entities;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateOrderDto
    {
        public int UserId { get; set; }
        public int StoreId { get; set; }
        public int ProductId { get; set; }
        public int ProductQuantity { get; set; }
    }
    public class UpdateOrderDto
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public bool isRemoved { get; set; }
    }
    public class GetOrderDto
    {
        public int Id { get; set; }
        public int? TransactionId { get; set; }
        public GetTransactionDto Transcation { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public int? StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public List<GetOrderProductDto> Products { get; set; }
        public bool? isPaid { get; set; }
        public bool? isCleared { get; set; }
        public string OrderNo { get; set; }
        public bool? isDelivered { get; set; }
        public string QRCode { get; set; }
    }
    public class GetOrderDetailsDto
    {
        public int Id { get; set; }
        public int? TransactionId { get; set; }
        public int UserId { get; set; }
        public int? StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public List<GetOrderProductDto> Products { get; set; }
        public bool isPaid { get; set; }
        public bool isCleared { get; set; }
        public string OrderNo { get; set; }
        public bool isDelivered { get; set; }
        public string QRCode { get; set; }
    }
    public class OrderResponse : BaseResponse
    {
        public List<GetOrderDto> Data { get; set; } = new List<GetOrderDto>();
    }
    public class CreateOrderOTCDto
    {
        public int StoreId { get; set; }
        public int? AttendedBy { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double VATRate { get; set; }
        public double Price { get; set; }
        public double TransactionFee { get; set; }
        public string OrderNo { get; set; }
        public List<CreateOrderOTCProductDto> OTCProduct { get; set; }
    }

    public class GetOrderOTCDto
    {
        public int Id { get; set; }
        public int? StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public int? AttendedBy { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<GetOrderOTCProductDto> Products { get; set; }
        public double? VAT { get; set; }
        public double? VATPrice { get; set; }
        public double? Price { get; set; }
        public double? TransactionFee { get; set; }
        public bool? isCleared { get; set; }
        public string OrderNo { get; set; }
    }
    public class OrderOTCResponse : BaseResponse
    {
        public List<GetOrderOTCDto> Data { get; set; } = new List<GetOrderOTCDto>();
    }
}
