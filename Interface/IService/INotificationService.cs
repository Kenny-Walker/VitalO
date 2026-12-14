using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface INotificationService
    {
        Task<NotificationResponse> GetNotifications();
        Task<BaseResponse> ViewNotification(SetViewNotificationDto setViewNotification);
        Task<NotificationResponse> GetAllNotificationsByUserId(int UserId);
    }
}
