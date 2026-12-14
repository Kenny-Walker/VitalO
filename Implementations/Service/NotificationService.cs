using VitalO.Entities;
using VitalO.Entities.Identity;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class NotificationService : INotificationService
    {
        INotificationRepo _notificationRepo;
        public NotificationService(INotificationRepo notificationRepo)
        {
            _notificationRepo = notificationRepo;
        }

        public async Task<NotificationResponse> GetAllNotificationsByUserId(int UserId)
        {
            var notification = await _notificationRepo.GetNotificationsByUserId(UserId);
            if (notification == null)
            {
                return new NotificationResponse()
                {
                    Data = null,
                    Message = "Couldn't Retrieve Notifications",
                    Success = false
                };
            }
            var NotificationsList = new List<GetNotificationDto>();
            foreach (var x in notification) NotificationsList.Add(GetNotificationDetails(x));
            return new NotificationResponse
            {
                Data = NotificationsList,
                Success = true,
                Message = "Notifications Retrieved Successfully"
            };
        }

        public async Task<NotificationResponse> GetNotifications()
        {
            var notification = await _notificationRepo.GetAllAsync();
            if (notification == null)
            {
                return new NotificationResponse()
                {
                    Data = null,
                    Message = "Couldn't Retrieve Notifications",
                    Success = false
                };
            }
            var NotificationsList = new List<GetNotificationDto>();
            foreach (var x in notification) NotificationsList.Add(GetNotificationDetails(x));
            return new NotificationResponse
            {
                Data = NotificationsList,
                Success = true,
                Message = "Notifications Retrieved Successfully"
            };
        }

        public GetNotificationDto GetNotificationDetails(Notification x)
        {
            return new GetNotificationDto()
            {
                Id = x.Id,
                UserId = x.UserId,
                Details = x.Details,
                EntityId = x.EntityId,
                Entity = x.Entity,
                Time = x.Time,
                User = new GetUserDto()
                {
                    Id = x.User.Id,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    Email = x.User.Email,
                    Picture = x.User.Picture,
                    PhoneNumber = x.User.PhoneNumber,
                    UserType = x.User.UserType,
                },
            };
        }

        public async Task<BaseResponse> ViewNotification(SetViewNotificationDto setViewNotification)
        {
            var notification = await _notificationRepo.GetAsync(x => x.Id == setViewNotification.Id && x.UserId == setViewNotification.UserId);
            if (notification == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to get notification",
                    Success = false
                };
            }
            notification.isViewed = true;
            await _notificationRepo.UpdateAsync(notification);
            return new BaseResponse()
            {
                Message = "Notification Updated",
                Success = true
            };
        }
    }
}
