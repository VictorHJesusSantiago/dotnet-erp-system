using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class Dashboard : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? OwnerId { get; set; }
    public bool IsDefault { get; set; }
    public bool IsPublic { get; set; }
    public int LayoutColumns { get; set; } = 12;
    public string? Theme { get; set; }
    public DashboardStatus Status { get; set; }
    public int SortOrder { get; set; }
    public ICollection<DashboardWidget> Widgets { get; set; } = new List<DashboardWidget>();
    public ICollection<DashboardShare> Shares { get; set; } = new List<DashboardShare>();
}

public enum DashboardStatus
{
    Draft,
    Active,
    Inactive,
    Archived
}
