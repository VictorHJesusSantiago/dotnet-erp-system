using ERP.Application.Interfaces;
using ERP.Domain.Entities.ProjectManagement;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    public TaskService(ITaskRepository taskRepository) => _taskRepository = taskRepository;
    public async Task<ProjectManagement.Task?> GetByIdAsync(Guid id) => await _taskRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<ProjectManagement.Task>> GetByProjectAsync(Guid projectId) =>
        await _taskRepository.GetByProjectAsync(projectId);
    public async Task<ProjectManagement.Task> CreateAsync(ProjectManagement.Task task) =>
        await _taskRepository.AddAsync(task);
    public async Task UpdateAsync(ProjectManagement.Task task) => await _taskRepository.UpdateAsync(task);
    public async Task DeleteAsync(Guid id) => await _taskRepository.DeleteAsync(id);
    public async Task AssignAsync(Guid taskId, string assigneeId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task != null) { task.AssignedTo = assigneeId; await _taskRepository.UpdateAsync(task); }
    }
    public async Task UpdateStatusAsync(Guid taskId, ProjectManagement.TaskStatus status)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task != null) { task.Status = status; await _taskRepository.UpdateAsync(task); }
    }
}
