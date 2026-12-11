namespace VitalO.Models.DTOs
{
    public class GetOrderProductDto
    {
        public int OrderId { get; set; }
        public GetOrderDto Order { get; set; }
        public int ProductId { get; set; }
        public GetProductDto Product { get; set; }
        public int ProductQuantity { get; set; }
    }
    public class GetOrderOTCProductDto
    {
        public int OrderId { get; set; }
        public GetOrderDto Order { get; set; }
        public int ProductId { get; set; }
        public GetProductDto Product { get; set; }
        public int ProductQuantity { get; set; }
    }
    public class CreateOrderOTCProductDto
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int ProductQuantity { get; set; }
    }
}
