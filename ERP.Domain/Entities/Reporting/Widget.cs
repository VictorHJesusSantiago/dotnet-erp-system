using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class Widget : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public WidgetType Type { get; set; }
    public string DataSource { get; set; } = string.Empty;
    public string? Configuration { get; set; }
    public string? RefreshInterval { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; } = true;
    public string? IconUrl { get; set; }
    public string Category { get; set; } = string.Empty;
}

public enum WidgetType
{
    Chart,
    Table,
    KPI,
    List,
    Gauge,
    Map,
    Custom
}
