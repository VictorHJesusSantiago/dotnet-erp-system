using ERP.Domain.Entities.ProjectManagement;

namespace ERP.Application.Interfaces;

public interface ITaskService
{
    Task<Task?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Task>> GetByProjectAsync(Guid projectId);
    Task<Task> CreateAsync(Task task);
    Task UpdateAsync(Task task);
    Task DeleteAsync(Guid id);
    Task AssignAsync(Guid taskId, string assigneeId);
    Task UpdateStatusAsync(Guid taskId, TaskStatus status);
}
