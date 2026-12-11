using VitalO.Contracts;
using VitalO.Entities;
using VitalO.Entities.Finance;

namespace VitalO.Models.DTOs
{
    public class AddSupplierDto
    {
        public string SupplierName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
    }
    public class AddStoreSupplierDto
    {
        public int SupplierId { get; set; }
        public int StoreId { get; set; }
    }
    public class GetSupplierDto
    {
        public int Id { get; set; }
        public string SupplierName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public List<GetStoreSupplierDto> Stores{ get; set; }
    }
    public class SupplierResponse : BaseResponse
    {
        public List<GetSupplierDto> Data { get; set; } = new List<GetSupplierDto>();
    }
}
