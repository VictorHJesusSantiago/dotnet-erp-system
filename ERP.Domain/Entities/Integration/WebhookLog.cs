using ERP.Domain.Common;

namespace ERP.Domain.Entities.Integration;

public class WebhookLog : BaseEntity
{
    public Guid WebhookId { get; set; }
    public Webhook Webhook { get; set; } = null!;
    public string EventType { get; set; } = string.Empty;
    public string RequestUrl { get; set; } = string.Empty;
    public string RequestMethod { get; set; } = string.Empty;
    public string? RequestHeaders { get; set; }
    public string? RequestBody { get; set; }
    public int? ResponseStatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime TriggeredDate { get; set; }
    public DateTime? ResponseDate { get; set; }
    public int DurationMs { get; set; }
    public int AttemptNumber { get; set; }
}
