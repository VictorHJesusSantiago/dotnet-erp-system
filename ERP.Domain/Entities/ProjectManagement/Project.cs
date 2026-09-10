using ERP.Domain.Common;

namespace ERP.Domain.Entities.ProjectManagement;

public class Project : BaseEntity, IAuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public ProjectStatus Status { get; set; }
    public ProjectPriority Priority { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public decimal ActualCost { get; set; }
    public decimal EstimatedHours { get; set; }
    public decimal ActualHours { get; set; }
    public decimal ProgressPercentage { get; set; }
    public string ProjectManagerId { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public string Notes { get; set; } = string.Empty;
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
    public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
    public ICollection<ProjectResource> Resources { get; set; } = new List<ProjectResource>();
    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public ICollection<ProjectExpense> Expenses { get; set; } = new List<ProjectExpense>();
}

public enum ProjectStatus
{
    Planning,
    Active,
    OnHold,
    Completed,
    Cancelled
}

public enum ProjectPriority
{
    Low,
    Medium,
    High,
    Critical
}
