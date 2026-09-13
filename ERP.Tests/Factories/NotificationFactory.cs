using ERP.Domain.Entities.Notification;

namespace ERP.Tests.Factories;

public static class NotificationFactory
{
    public static Notification CreateNotification(string userId = "user1", string title = "Test Notification")
    {
        return new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            Message = "This is a test notification",
            Type = NotificationType.Info,
            Priority = NotificationPriority.Medium,
            IsRead = false
        };
    }
}
