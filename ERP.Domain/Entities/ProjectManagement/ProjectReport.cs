using ERP.Domain.Common;

namespace ERP.Domain.Entities.ProjectManagement;

public class ProjectReport : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public ReportCategory Category { get; set; }
    public DateTime ReportDate { get; set; }
    public string Content { get; set; } = string.Empty;
    public decimal? HoursWorked { get; set; }
    public decimal? CostIncurred { get; set; }
    public decimal? ProgressPercentage { get; set; }
    public string? PreparedBy { get; set; }
    public ReportStatus Status { get; set; }
    public string? FilePath { get; set; }
}

public enum ReportCategory
{
    Weekly,
    Monthly,
    Status,
    Progress,
    Financial,
    Custom
}

public enum ReportStatus
{
    Draft,
    Submitted,
    Approved,
    Rejected,
    Archived
}
