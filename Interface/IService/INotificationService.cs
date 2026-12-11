using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface INotificationService
    {
        Task<BaseResponse> GetNotification(int Id);
        Task<BaseResponse> ViewNotification(SetViewNotificationDto setViewNotification);
        Task<NotificationResponse> GetAllNotificationsByUserId(int UserId);
    }
}
