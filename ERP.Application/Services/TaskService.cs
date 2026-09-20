using ERP.Application.Interfaces;
using ERP.Domain.Interfaces;
using ProjectTask = ERP.Domain.Entities.ProjectManagement.Task;
using ProjectTaskStatus = ERP.Domain.Entities.ProjectManagement.TaskStatus;

namespace ERP.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    public TaskService(ITaskRepository taskRepository) => _taskRepository = taskRepository;
    public async System.Threading.Tasks.Task<ProjectTask?> GetByIdAsync(Guid id) => await _taskRepository.GetByIdAsync(id);
    public async System.Threading.Tasks.Task<IReadOnlyList<ProjectTask>> GetByProjectAsync(Guid projectId) =>
        await _taskRepository.GetByProjectAsync(projectId);
    public async System.Threading.Tasks.Task<ProjectTask> CreateAsync(ProjectTask task) =>
        await _taskRepository.AddAsync(task);
    public async System.Threading.Tasks.Task UpdateAsync(ProjectTask task) => await _taskRepository.UpdateAsync(task);
    public async System.Threading.Tasks.Task DeleteAsync(Guid id) => await _taskRepository.DeleteAsync(id);
    public async System.Threading.Tasks.Task AssignAsync(Guid taskId, string assigneeId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task != null) { task.AssignedTo = assigneeId; await _taskRepository.UpdateAsync(task); }
    }
    public async System.Threading.Tasks.Task UpdateStatusAsync(Guid taskId, ProjectTaskStatus status)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task != null) { task.Status = status; await _taskRepository.UpdateAsync(task); }
    }
}
