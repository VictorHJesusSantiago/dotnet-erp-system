using ERP.Domain.Entities.ProjectManagement;
using ProjectTask = ERP.Domain.Entities.ProjectManagement.Task;
using ProjectTaskStatus = ERP.Domain.Entities.ProjectManagement.TaskStatus;

namespace ERP.Domain.Interfaces;

public interface ITaskRepository : IRepository<ProjectTask>
{
    Task<IReadOnlyList<ProjectTask>> GetByProjectAsync(Guid projectId);
    Task<IReadOnlyList<ProjectTask>> GetByAssigneeAsync(string assigneeId);
    Task<IReadOnlyList<ProjectTask>> GetByStatusAsync(ProjectTaskStatus status);
    Task<ProjectTask?> GetWithDependenciesAsync(Guid id);
}
