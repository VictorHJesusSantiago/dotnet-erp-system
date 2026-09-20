using ERP.Domain.Common;

namespace ERP.Domain.Entities.Reporting;

public class Report : BaseEntity, IAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public ReportCategory Category { get; set; }
    public string Module { get; set; } = string.Empty;
    public string QueryDefinition { get; set; } = string.Empty;
    public string? ChartConfiguration { get; set; }
    public string? FilterParameters { get; set; }
    public bool IsPublic { get; set; }
    public string? OwnerId { get; set; }
    public ReportStatus Status { get; set; }
    public DateTime? LastRunDate { get; set; }
    public int RunCount { get; set; }
    public string? FilePath { get; set; }
    public ICollection<ReportSchedule> Schedules { get; set; } = new List<ReportSchedule>();
}

public enum ReportCategory
{
    Financial,
    HR,
    Sales,
    Inventory,
    SupplyChain,
    Manufacturing,
    Project,
    CRM,
    Custom
}

public enum ReportStatus
{
    Draft,
    Active,
    Inactive,
    Archived
}
