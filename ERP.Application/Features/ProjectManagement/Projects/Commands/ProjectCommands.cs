using ERP.Application.DTOs.ProjectManagement;
using MediatR;
using DependencyKind = ERP.Domain.Entities.ProjectManagement.DependencyType;
using ProjectTaskPriority = ERP.Domain.Entities.ProjectManagement.TaskPriority;
using ProjectTaskStatus = ERP.Domain.Entities.ProjectManagement.TaskStatus;

namespace ERP.Application.Features.ProjectManagement.Projects.Commands;

public record CreateProjectCommand(
    string ProjectCode,
    string Name,
    string? Description,
    Guid? ClientId,
    DateTime StartDate,
    DateTime? EndDate,
    decimal? Budget,
    string? Currency,
    Guid? ProjectManagerId,
    string? Notes
) : IRequest<Guid>;

public record UpdateProjectCommand(
    Guid Id,
    string Name,
    string? Description,
    DateTime? EndDate,
    decimal? Budget,
    string? Notes
) : IRequest<Unit>;

public record DeleteProjectCommand(Guid Id) : IRequest<Unit>;

public record ArchiveProjectCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record RestoreProjectCommand(Guid Id) : IRequest<Unit>;

public record StartProjectCommand(Guid Id) : IRequest<Unit>;

public record CompleteProjectCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record CancelProjectCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record HoldProjectCommand(Guid Id, string? Reason) : IRequest<Unit>;

public record ResumeProjectCommand(Guid Id, string? Notes) : IRequest<Unit>;

public record CreateTaskCommand(
    Guid ProjectId,
    string TaskCode,
    string Name,
    string? Description,
    Guid? AssigneeId,
    ProjectTaskPriority Priority,
    DateTime? StartDate,
    DateTime? DueDate,
    decimal? EstimatedHours
) : IRequest<Guid>;

public record UpdateTaskCommand(
    Guid Id,
    string Name,
    string? Description,
    Guid? AssigneeId,
    ProjectTaskPriority Priority,
    ProjectTaskStatus Status,
    DateTime? StartDate,
    DateTime? DueDate,
    decimal? EstimatedHours,
    decimal? ActualHours
) : IRequest<Unit>;

public record DeleteTaskCommand(Guid Id) : IRequest<Unit>;

public record AddTaskDependencyCommand(
    Guid TaskId,
    Guid DependsOnTaskId,
    DependencyKind Type
) : IRequest<Unit>;

public record RemoveTaskDependencyCommand(Guid TaskId, Guid DependsOnTaskId) : IRequest<Unit>;

public record LogTimeEntryCommand(
    Guid ProjectId,
    Guid? TaskId,
    Guid UserId,
    DateTime Date,
    decimal Hours,
    string? Description,
    bool IsBillable
) : IRequest<Guid>;

public record LogProjectExpenseCommand(
    Guid ProjectId,
    Guid? TaskId,
    string Category,
    decimal Amount,
    string Currency,
    DateTime Date,
    string Description,
    string? ReceiptUrl
) : IRequest<Guid>;
