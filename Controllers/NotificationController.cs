using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Notification]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        INotificationService _NotificationService;
        public NotificationController(INotificationService NotificationService)
        {
            _NotificationService = NotificationService;
        }


        [HttpGet("GetUserNotifications")]
        public async Task<IActionResult> GetUserNotification(int UserId)
        {
            var Notification = await _NotificationService.GetAllNotificationsByUserId(UserId); return Ok(Notification);
        }

        [HttpGet("GetNotifications")]
        public async Task<IActionResult> GetNotification()
        {
            var Notification = await _NotificationService.GetNotifications(); return Ok(Notification);
        }
    }
}
