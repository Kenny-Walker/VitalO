using VitalO.Entities;
using VitalO.Entities.Workers;

namespace VitalO.Models.DTOs
{
    public class AssignStoreEmployeeDto
    {
        public int StoreId { get; set; }
        public int EmployeeId { get; set; }
    }

    public class GetStoreEmployeeDto
    {
        public int StoreId { get; set; }
        public GetStoreDetailsDto Store { get; set; }
        public int EmployeeId { get; set; }
        public GetEmployeeDto Employee { get; set; }
    }
    public class StoreEmployeeResponse : BaseResponse
    {
        public List<GetStoreEmployeeDto> Data { get; set; } = new List<GetStoreEmployeeDto>();
    }
}
