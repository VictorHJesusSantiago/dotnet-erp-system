using ERP.Domain.Entities.ProjectManagement;

namespace ERP.Domain.Interfaces;

public interface ITaskRepository : IRepository<Task>
{
    Task<IReadOnlyList<Task>> GetByProjectAsync(Guid projectId);
    Task<IReadOnlyList<Task>> GetByAssigneeAsync(string assigneeId);
    Task<IReadOnlyList<Task>> GetByStatusAsync(TaskStatus status);
    Task<Task?> GetWithDependenciesAsync(Guid id);
}
