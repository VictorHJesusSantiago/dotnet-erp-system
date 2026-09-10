using ERP.Domain.Common;

namespace ERP.Domain.Entities.Notification;

public class Notification : BaseEntity, IAuditableEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string Module { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? EntityType { get; set; }
    public string? ActionUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadDate { get; set; }
    public bool IsDismissed { get; set; }
    public DateTime? DismissedDate { get; set; }
    public NotificationPriority Priority { get; set; }
    public ICollection<NotificationLog> Logs { get; set; } = new List<NotificationLog>();
}

public enum NotificationType
{
    Info,
    Warning,
    Error,
    Success,
    Reminder,
    Alert,
    System
}

public enum NotificationPriority
{
    Low,
    Medium,
    High,
    Urgent
}
