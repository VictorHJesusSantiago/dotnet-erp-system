using ERP.Domain.Common;

namespace ERP.Domain.Entities.Integration;

public class APIConnector : BaseEntity, IAuditableEntity
{
    public Guid ExternalSystemId { get; set; }
    public ExternalSystem ExternalSystem { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? RequestTemplate { get; set; }
    public string? ResponseMapping { get; set; }
    public string? Headers { get; set; }
    public bool IsActive { get; set; } = true;
    public int RateLimitPerMinute { get; set; }
    public int TimeoutSeconds { get; set; } = 30;
    public ICollection<DataMapping> DataMappings { get; set; } = new List<DataMapping>();
    public ICollection<APIConnectorLog> Logs { get; set; } = new List<APIConnectorLog>();
}
