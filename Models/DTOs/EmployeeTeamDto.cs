using VitalO.Contracts;
using VitalO.Entities.Identity;
using VitalO.Entities.Workers;

namespace VitalO.Models.DTOs
{
    public class AddEmployeeTeamDto
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
    }
    public class AddOwnerTeamDto
    {
        public int TeamId { get; set; }
        public int UserOwnerId { get; set; }
    }
    public class GetEmployeeTeamDto
    {
        public int TeamId { get; set; }
        public GetTeamDto Team { get; set; }
        public int? UserId { get; set; }
        public GetEmployeeDto Employee { get; set; }
        public int? UserOwnerId { get; set; }
        public GetOwnerDto Owner { get; set; }
    }
    public class EmployeeTeamResponse : BaseResponse
    {
        public List<GetEmployeeTeamDto> Data { get; set; } = new List<GetEmployeeTeamDto>();
    }
}
