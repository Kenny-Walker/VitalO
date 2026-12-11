using VitalO.Contracts;
using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class CreateStoreDto
    {
        public string StoreName { get; set; }
    }
    public class AssignManagerDto
    {
        public int EmployeeId { get; set; }
        public int StoreId { get; set; }
    }
    public class UpdateStoreDto
    {
        public int Id { get; set; }
        public string StoreName { get; set; }
    }
    public class AddStoreLocationDto
    {
        public int Id { get; set; }
        public decimal Longitude { get; set; }
        public decimal Latitude { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string City { get; set; }
    }
    public class GetStoreDto
    {
        public int Id { get; set; }
        public int? ManagerId { get; set; }
        public GetEmployeeDto Manager { get; set; }
        public List<GetStoreEmployeeDto> StoreEmployees { get; set; }
        public List<GetStoreSupplierDto> Suppliers { get; set; }
        public int? RegionId { get; set; }
        public string StoreName { get; set; }
        public List<GetProductDto> Product { get; set; }
        public string? QRCode { get; set; }
        public string? Address { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        public GetAccountDto Account { get; set; }
    }
    public class GetStoreDetailsDto
    {
        public int Id { get; set; }
        public string StoreName { get; set; }
        public string? Address { get; set; }
        public string QRCode { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
    }
    public class StoreResponse : BaseResponse
    {
        public List<GetStoreDto> Data { get; set; } = new List<GetStoreDto>();
    }
    public class StoreDetailsResponse : BaseResponse
    {
        public List<GetStoreDetailsDto> Data { get; set; } = new List<GetStoreDetailsDto>();
    }
}
