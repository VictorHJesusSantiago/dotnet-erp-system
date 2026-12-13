using ERP.Domain.Entities.Notification;

namespace ERP.Application.Interfaces;

public interface INotificationService
{
    Task SendNotificationAsync(string userId, string title, string message, NotificationType type);
    Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(string userId);
    Task<int> GetUnreadCountAsync(string userId);
    Task MarkAsReadAsync(Guid notificationId, string userId);
    Task MarkAllAsReadAsync(string userId);
}
