using VitalO.Entities;

namespace VitalO.Models.DTOs
{
    public class FileComplaintDto
    {
        public int UserId { get; set; }
        public string Details { get; set; }
        public IFormFile? File { get; set; }
    }
    public class UpdateComplaintDto
    {
        public int Id { get; set; }
        public string Details { get; set; }
        public IFormFile? File { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
    public class ResolveComplaintDto
    {
        public int Id { get; set; }
        public bool isResolved { get; set; }
    }
    public class GetComplaintDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public GetCustomerDto Customer { get; set; } 
        public string Details { get; set; }
        public string? File { get; set; }
        public DateTime Date { get; set; }
        public bool isResolved { get; set; }
    }
    public class ComplaintResponse : BaseResponse
    {
        public List<GetComplaintDto> Data { get; set; } = new List<GetComplaintDto>();
    }
}
