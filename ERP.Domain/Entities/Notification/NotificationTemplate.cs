using ERP.Domain.Common;

namespace ERP.Domain.Entities.Notification;

public class NotificationTemplate : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string Module { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
    public string? Parameters { get; set; }
    public string? CreatedBy { get; set; }
    public int UsageCount { get; set; }
}
