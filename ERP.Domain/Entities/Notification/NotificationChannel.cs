using ERP.Domain.Common;

namespace ERP.Domain.Entities.Notification;

public class NotificationChannel : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public ChannelType Type { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Configuration { get; set; }
    public string? Endpoint { get; set; }
    public string? ApiKey { get; set; }
    public int Priority { get; set; }
    public string? Description { get; set; }
    public ICollection<NotificationLog> Logs { get; set; } = new List<NotificationLog>();
}

public enum ChannelType
{
    InApp,
    Email,
    SMS,
    Push,
    Webhook,
    Slack,
    Teams
}
