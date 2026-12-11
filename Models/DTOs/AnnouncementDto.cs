using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class CreateAnnouncementDto
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public string AnnouncementDetails { get; set; }
        public IFormFile? Picture { get; set; }
        public DateTime Date { get; set; }
    }
    public class UpdateAnnouncementDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string AnnouncementDetails { get; set; }
        public IFormFile? Picture { get; set; }
        public DateTime Date { get; set; }
    }
    public class GetAnnouncementDto
    {
        public int Id { get; set; }
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public GetUserDto User { get; set; }
        public string AnnouncementDetails { get; set; }
        public string? Picture { get; set; }
        public DateTime Date { get; set; }
    }
    public class AnnouncementResponse : BaseResponse
    {
        public List<GetAnnouncementDto> Data { get; set; } = new List<GetAnnouncementDto>();
    }

}
