using VitalO.Contracts;
using VitalO.Entities.Finance;

namespace VitalO.Models.DTOs
{
    public class AddSalaryDto
    {
        public int EmployeeId { get; set; }
        public int PAYEId { get; set; }
        public double SalaryAmount { get; set; }
    }
    public class UpdateSalaryDto
    {
        public int EmployeeId { get; set; }
        public int PAYEId { get; set; }
        public double SalaryAmount { get; set; }
    }
    public class GetSalaryDto
    {
        public int? EmployeeId { get; set; }
        public int? PAYEId { get; set; }
        public GetPAYEDto PAYE { get; set; }
        public double SalaryAmount { get; set; }
        public double? PAYETax { get; set; }
        public double? NETpay { get; set; }
    }
    public class SalaryResponse : BaseResponse
    {
        public List<GetSalaryDto> Data { get; set; } = new List<GetSalaryDto>();
    }
}
