using ERP.Application.DTOs.ProjectManagement;
using ERP.Domain.Entities.ProjectManagement;
using MediatR;

namespace ERP.Application.Features.ProjectManagement.Projects.Queries;

public record GetProjectsQuery(
    string? SearchTerm = null,
    string? Status = null,
    Guid? ProjectManagerId = null,
    Guid? ClientId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? SortBy = null,
    bool SortDescending = false,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginatedList<ProjectListDto>>;

public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDetailDto>;

public record GetProjectByCodeQuery(string Code) : IRequest<ProjectDetailDto>;

public record GetProjectTasksQuery(
    Guid ProjectId,
    string? Status = null,
    Guid? AssigneeId = null,
    TaskPriority? Priority = null
) : IRequest<IReadOnlyList<TaskDto>>;

public record GetProjectTaskByIdQuery(Guid TaskId) : IRequest<TaskDetailDto>;

public record GetProjectMilestonesQuery(Guid ProjectId) : IRequest<IReadOnlyList<MilestoneDto>>;

public record GetProjectTimeEntriesQuery(
    Guid ProjectId,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    Guid? UserId = null
) : IRequest<IReadOnlyList<TimeEntryDto>>;

public record GetProjectExpensesQuery(
    Guid ProjectId,
    string? Category = null
) : IRequest<IReadOnlyList<ProjectExpenseDto>>;

public record GetProjectSummaryQuery(Guid Id) : IRequest<ProjectSummaryDto>;

public record GetProjectGanttDataQuery(Guid Id) : IRequest<GanttDataDto>;

public record ExportProjectsQuery(string Format, List<string>? Columns = null) : IRequest<byte[]>;

public class ProjectListDto
{
    public Guid Id { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ClientName { get; set; }
    public string? ProjectManager { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal BudgetUtilization => Budget > 0 ? (SpentAmount / Budget.Value) * 100 : 0;
    public string Status { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public decimal ProgressPercentage => TotalTasks > 0 ? (decimal)CompletedTasks / TotalTasks * 100 : 0;
}

public class ProjectDetailDto
{
    public Guid Id { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ClientId { get; set; }
    public string? ClientName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public string Currency { get; set; } = "USD";
    public Guid? ProjectManagerId { get; set; }
    public string? ProjectManager { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal TotalHoursLogged { get; set; }
    public decimal TotalExpenses { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public List<TaskDto> Tasks { get; set; } = new();
    public List<MilestoneDto> Milestones { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class TaskDto
{
    public Guid Id { get; set; }
    public string TaskCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal ActualHours { get; set; }
    public int DependencyCount { get; set; }
}

public class TaskDetailDto
{
    public Guid Id { get; set; }
    public string TaskCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public Guid? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal ActualHours { get; set; }
    public List<TaskDependencyDto> Dependencies { get; set; } = new();
    public List<TaskDependencyDto> Dependents { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class TaskDependencyDto
{
    public Guid TaskId { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public string DependencyType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class MilestoneDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
}

public class TimeEntryDto
{
    public Guid Id { get; set; }
    public Guid? TaskId { get; set; }
    public string? TaskName { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string? Description { get; set; }
    public bool IsBillable { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class ProjectExpenseDto
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ReceiptUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ApprovedBy { get; set; }
}

public class ProjectSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal ProgressPercentage { get; set; }
    public decimal? Budget { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal RemainingBudget { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public decimal TotalHoursLogged { get; set; }
    public decimal TotalExpenses { get; set; }
    public List<ChartDataDto> TaskStatusDistribution { get; set; } = new();
    public List<ChartDataDto> HoursByWeek { get; set; } = new();
    public List<ChartDataDto> ExpensesByCategory { get; set; } = new();
}

public class GanttDataDto
{
    public List<GanttTaskDto> Tasks { get; set; } = new();
    public List<GanttDependencyDto> Dependencies { get; set; } = new();
}

public class GanttTaskDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Progress { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string? AssigneeName { get; set; }
    public bool IsMilestone { get; set; }
}

public class GanttDependencyDto
{
    public Guid FromTaskId { get; set; }
    public Guid ToTaskId { get; set; }
    public string Type { get; set; } = string.Empty;
}
