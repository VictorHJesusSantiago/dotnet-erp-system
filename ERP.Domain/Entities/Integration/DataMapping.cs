using ERP.Domain.Common;

namespace ERP.Domain.Entities.Integration;

public class DataMapping : BaseEntity, IAuditableEntity
{
    public Guid APIConnectorId { get; set; }
    public APIConnector APIConnector { get; set; } = null!;
    public string SourceField { get; set; } = string.Empty;
    public string TargetField { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public string? Transformation { get; set; }
    public bool IsRequired { get; set; }
    public string? DefaultValue { get; set; }
    public string? ValidationRule { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}
