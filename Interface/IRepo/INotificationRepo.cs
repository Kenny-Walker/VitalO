using VitalO.Entities;

namespace VitalO.Interface.IRepo
{
    public interface INotificationRepo : IGenericRepo<Notification>
    {
        Task<Notification> GetNotification(int Id);
        Task<IList<Notification>> GetNotificationsByUserId(int UserId);
    }
}
