using VitalO.Contracts;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateMeetingDto
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public string MeetingName { get; set; }
        public string MeetingPurpose { get; set; }
        public string? MeetingLink { get; set; }
        public DateTime Date { get; set; }
    }
    public class UpdateMeetingDto
    {
        public int Id { get; set; }
        public string MeetingName { get; set; }
        public string MeetingPurpose { get; set; }
        public string? MeetingLink { get; set; }
        public DateTime Date { get; set; }
    }
    public class GetMeetingDto
    {
        public int Id { get; set; }
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public string MeetingName { get; set; }
        public string MeetingPurpose { get; set; }
        public string? MeetingLink { get; set; }
        public DateTime Date { get; set; }
    }
    public class MeetingResponse : BaseResponse
    {
        public List<GetMeetingDto> Data { get; set; } = new List<GetMeetingDto>();
    }
}
