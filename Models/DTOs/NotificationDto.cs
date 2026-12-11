using VitalO.Entities.Enums;
using VitalO.Entities.Identity;

namespace VitalO.Models.DTOs
{
    public class SetViewNotificationDto
    {
        public int UserId { get; set; }
        public int Id { get; set; }
    }
    public class GetNotificationDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public GetUserDto User { get; set; }
        public int EntityId { get; set; }
        public EntityType Entity { get; set; }
        public string Details { get; set; }
        public DateTime Time { get; set; } = DateTime.UtcNow;
        public bool? isViewed { get; set; } = false;
    }
    public class NotificationResponse : BaseResponse
    {
        public List<GetNotificationDto> Data { get; set; } = new List<GetNotificationDto>();
    }
    public class SingleNotificationResponse : BaseResponse
    {
        public GetNotificationDto Data { get; set; } = new GetNotificationDto();
    }
}
