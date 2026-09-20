using ProjectTask = ERP.Domain.Entities.ProjectManagement.Task;
using ProjectTaskStatus = ERP.Domain.Entities.ProjectManagement.TaskStatus;

namespace ERP.Application.Interfaces;

public interface ITaskService
{
    System.Threading.Tasks.Task<ProjectTask?> GetByIdAsync(Guid id);
    System.Threading.Tasks.Task<IReadOnlyList<ProjectTask>> GetByProjectAsync(Guid projectId);
    System.Threading.Tasks.Task<ProjectTask> CreateAsync(ProjectTask task);
    System.Threading.Tasks.Task UpdateAsync(ProjectTask task);
    System.Threading.Tasks.Task DeleteAsync(Guid id);
    System.Threading.Tasks.Task AssignAsync(Guid taskId, string assigneeId);
    System.Threading.Tasks.Task UpdateStatusAsync(Guid taskId, ProjectTaskStatus status);
}
