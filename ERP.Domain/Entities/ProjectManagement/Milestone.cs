using ERP.Domain.Common;

namespace ERP.Domain.Entities.ProjectManagement;

public class Milestone : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public MilestoneStatus Status { get; set; }
    public decimal? Amount { get; set; }
    public bool IsBillable { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public enum MilestoneStatus
{
    Pending,
    InProgress,
    Completed,
    Overdue
}
