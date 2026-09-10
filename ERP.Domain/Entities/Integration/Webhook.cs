using ERP.Domain.Common;

namespace ERP.Domain.Entities.Integration;

public class Webhook : BaseEntity, IAuditableEntity
{
    public Guid ExternalSystemId { get; set; }
    public ExternalSystem ExternalSystem { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public WebhookMethod Method { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Headers { get; set; }
    public string? PayloadTemplate { get; set; }
    public int RetryCount { get; set; } = 3;
    public int TimeoutSeconds { get; set; } = 30;
    public DateTime? LastTriggeredDate { get; set; }
    public WebhookStatus Status { get; set; }
    public ICollection<WebhookLog> Logs { get; set; } = new List<WebhookLog>();
}

public enum WebhookMethod
{
    GET,
    POST,
    PUT,
    DELETE,
    PATCH
}

public enum WebhookStatus
{
    Active,
    Inactive,
    Failed
}
