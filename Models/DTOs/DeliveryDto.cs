using VitalO.Contracts;
using VitalO.Entities;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateDeliveryDto
    {
        public int StoreId { get; set; }
        public int UserId { get; set; }
        public int OrderId { get; set; }
    }
    public class UpdateDeliveryDto
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
    }
    public class GetDeliveryDto
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public int OrderId { get; set; }
        public GetOrderDto Order { get; set; }
        public bool DeliveryStatus { get; set; }
        public DateTime DeliveryDate { get; set; } = DateTime.Now;
    }
    public class DeliveryResponse : BaseResponse
    {
        public List<GetDeliveryDto> Data { get; set; } = new List<GetDeliveryDto>();
    }
}
