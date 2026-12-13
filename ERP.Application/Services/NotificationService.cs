using ERP.Application.Interfaces;
using ERP.Domain.Entities.Notification;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    public NotificationService(INotificationRepository notificationRepository) => _notificationRepository = notificationRepository;
    public async Task SendNotificationAsync(string userId, string title, string message, NotificationType type)
    {
        var notification = new Notification { UserId = userId, Title = title, Message = message, Type = type, IsRead = false, Priority = NotificationPriority.Medium };
        await _notificationRepository.AddAsync(notification);
    }
    public async Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(string userId) =>
        await _notificationRepository.GetByUserIdAsync(userId);
    public async Task<int> GetUnreadCountAsync(string userId) =>
        await _notificationRepository.GetUnreadCountAsync(userId);
    public async Task MarkAsReadAsync(Guid notificationId, string userId)
    {
        var notification = await _notificationRepository.GetByIdAsync(notificationId);
        if (notification != null && string.Equals(notification.UserId, userId, StringComparison.Ordinal))
        {
            notification.IsRead = true;
            notification.ReadDate = DateTime.UtcNow;
            await _notificationRepository.UpdateAsync(notification);
        }
    }
    public async Task MarkAllAsReadAsync(string userId)
    {
        var notifications = await _notificationRepository.GetUnreadByUserIdAsync(userId);
        foreach (var n in notifications) { n.IsRead = true; n.ReadDate = DateTime.UtcNow; await _notificationRepository.UpdateAsync(n); }
    }
}
