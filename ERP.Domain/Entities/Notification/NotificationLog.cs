using ERP.Domain.Common;

namespace ERP.Domain.Entities.Notification;

public class NotificationLog : BaseEntity
{
    public Guid NotificationId { get; set; }
    public Notification Notification { get; set; } = null!;
    public Guid ChannelId { get; set; }
    public NotificationChannel Channel { get; set; } = null!;
    public NotificationLogStatus Status { get; set; }
    public DateTime SentDate { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public DateTime? OpenedDate { get; set; }
    public string? ErrorMessage { get; set; }
    public int RetryCount { get; set; }
    public string? ExternalId { get; set; }
}

public enum NotificationLogStatus
{
    Pending,
    Sent,
    Delivered,
    Opened,
    Failed,
    Bounced
}
