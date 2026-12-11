using VitalO.Entities;
using VitalO.Entities.Enums;

namespace VitalO.Models.DTOs
{
    public class CreateProductDto
    {
        public int StoreId { get; set; }
        public string ProductName { get; set; }
        public IFormFile? ProductImage { get; set; }
        public string Description { get; set; }
        public ProductType Type { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public IFormFile? ProductImage { get; set; }
        public string Description { get; set; }
        public ProductType Type { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
    public class GetProductDto
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string Description { get; set; }
        public ProductType Type { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string QRCode { get; set; }
    }
    public class GetProductDetailsDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string Description { get; set; }
        public ProductType Type { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string QRCode { get; set; }
    }
    public class ProductResponse : BaseResponse
    {
        public List<GetProductDto> Data { get; set; } = new List<GetProductDto>();
    }
}
