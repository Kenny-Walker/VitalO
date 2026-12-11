using VitalO.Contracts;
using VitalO.Entities.Enums;

namespace VitalO.Models.DTOs
{
    public class CreatePAYEDto
    {
        public EmployeeType EmployeeType { get; set; }
        public double PAYERate { get; set; }
    }
    public class UpdatePAYEDto
    {
        public int Id { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public double PAYERate { get; set; }
    }
    public class GetPAYEDto
    {
        public int Id { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public double PAYERate { get; set; }
    }
    public class PAYEResponse : BaseResponse
    {
        public List<GetPAYEDto> Data { get; set; } = new List<GetPAYEDto>();
    }
}
