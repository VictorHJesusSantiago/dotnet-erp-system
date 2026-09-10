using ERP.Domain.Common;

namespace ERP.Domain.Entities.ProjectManagement;

public class TaskDependency : BaseEntity
{
    public Guid TaskId { get; set; }
    public Task Task { get; set; } = null!;
    public Guid DependsOnTaskId { get; set; }
    public Task DependsOnTask { get; set; } = null!;
    public DependencyType Type { get; set; }
}

public enum DependencyType
{
    FinishToStart,
    StartToStart,
    FinishToFinish,
    StartToFinish
}
