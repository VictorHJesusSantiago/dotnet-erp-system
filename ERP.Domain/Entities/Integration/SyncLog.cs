using ERP.Domain.Common;

namespace ERP.Domain.Entities.Integration;

public class SyncLog : BaseEntity
{
    public Guid ExternalSystemId { get; set; }
    public ExternalSystem ExternalSystem { get; set; } = null!;
    public string EntityType { get; set; } = string.Empty;
    public SyncDirection Direction { get; set; }
    public SyncStatus Status { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int RecordsProcessed { get; set; }
    public int RecordsSucceeded { get; set; }
    public int RecordsFailed { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ResponseData { get; set; }
    public string? RequestData { get; set; }
    public string? CorrelationId { get; set; }
}

public enum SyncDirection
{
    Inbound,
    Outbound,
    Bidirectional
}

public enum SyncStatus
{
    InProgress,
    Completed,
    Failed,
    Cancelled,
    Partial
}
