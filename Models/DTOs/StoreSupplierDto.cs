namespace VitalO.Models.DTOs
{
    public class GetStoreSupplierDto
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public GetSupplierDto Supplier { get; set; }
        public int StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
    }
    public class StoreSupplierResponse : BaseResponse
    {
        public List<GetStoreSupplierDto> Data { get; set; } = new List<GetStoreSupplierDto>();
    }
}
