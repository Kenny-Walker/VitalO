namespace VitalO.Models.DTOs
{
    public class CreatePaySlipDto
    {
        public int EmployeeId { get; set; }
    }
    public class GetPaySlipDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public GetEmployeeDto Employee { get; set; }
        public GetSalaryDto Salary { get; set; }
        public bool isPaid { get; set; }
        public DateOnly DatePaid { get; set; }
        public DateOnly DueDate { get; set; } 
    }
    public class PaySlipResponse : BaseResponse
    {
        public List<GetPaySlipDto> Data { get; set; } = new List<GetPaySlipDto>();
    }
}
