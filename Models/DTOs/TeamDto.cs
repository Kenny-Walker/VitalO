using VitalO.Contracts;
using VitalO.Entities.Enums;
using VitalO.Entities.Workers;

namespace VitalO.Models.DTOs
{
    public class CreateTeamDto
    {
        public int UserId { get; set; }
        public string TeamName { get; set; }
        public TeamType teamType { get; set; }
    }
    public class UpdateTeamDto
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; }
    }
    public class GetTeamDto
    {
        public int Id { get; set; }
        public string TeamName { get; set; }
        public TeamType teamType { get; set; }
        public List<GetEmployeeTeamDto> Employees { get; set; }
        public List<GetMeetingDto> Meeting { get; set; }
        public List<GetAnnouncementDto> Announcement { get; set; }
    }
    public class TeamResponse : BaseResponse
    {
        public List<GetTeamDto> Data { get; set; } = new List<GetTeamDto>();
    }
}
