using ERP.Domain.Common;

namespace ERP.Domain.Entities.ProjectManagement;

public class Task : BaseEntity, IAuditableEntity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal EstimatedHours { get; set; }
    public decimal ActualHours { get; set; }
    public decimal ProgressPercentage { get; set; }
    public string? AssignedTo { get; set; }
    public Guid? ParentTaskId { get; set; }
    public Task? ParentTask { get; set; }
    public string Tags { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public bool IsBillable { get; set; } = true;
    public decimal? HourlyRate { get; set; }
    public ICollection<Task> SubTasks { get; set; } = new List<Task>();
    public ICollection<TaskDependency> Dependencies { get; set; } = new List<TaskDependency>();
    public ICollection<TaskDependency> DependentOn { get; set; } = new List<TaskDependency>();
    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
}

public enum TaskStatus
{
    Todo,
    InProgress,
    OnHold,
    Completed,
    Cancelled,
    Blocked
}

public enum TaskPriority
{
    Low,
    Medium,
    High,
    Urgent
}
