using ERP.Application.DTOs.Notification;

namespace ERP.Infrastructure.Services.Notification;

public interface INotificationService
{
    Task<NotificationDto> SendAsync(SendNotificationRequest request, CancellationToken cancellationToken = default);
    Task SendBulkAsync(IEnumerable<SendNotificationRequest> requests, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationDto>> GetUserNotificationsAsync(Guid userId, bool unreadOnly = false, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(Guid notificationId, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid notificationId, CancellationToken cancellationToken = default);
    Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default);
}
