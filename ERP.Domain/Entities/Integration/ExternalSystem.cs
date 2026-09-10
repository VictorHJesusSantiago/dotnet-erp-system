using ERP.Domain.Common;

namespace ERP.Domain.Entities.Integration;

public class ExternalSystem : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ExternalSystemType Type { get; set; }
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string? ApiSecret { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? TokenExpiry { get; set; }
    public ExternalSystemStatus Status { get; set; }
    public bool IsActive { get; set; } = true;
    public int SyncIntervalMinutes { get; set; }
    public DateTime? LastSyncDate { get; set; }
    public string? Configuration { get; set; }
    public string? ErrorHandler { get; set; }
    public ICollection<SyncLog> SyncLogs { get; set; } = new List<SyncLog>();
    public ICollection<Webhook> Webhooks { get; set; } = new List<Webhook>();
    public ICollection<APIConnector> APIConnectors { get; set; } = new List<APIConnector>();
}

public enum ExternalSystemType
{
    ERP,
    CRM,
    Accounting,
    Payment,
    Shipping,
    Email,
    SMS,
    Social,
    Custom
}

public enum ExternalSystemStatus
{
    Active,
    Inactive,
    Error,
    Maintenance
}
