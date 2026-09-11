using ERP.Domain.Entities.ProjectManagement;

namespace ERP.Domain.Interfaces;

public interface IProjectRepository : IRepository<Project>
{
    Task<Project?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Project>> GetByStatusAsync(ProjectStatus status);
    Task<IReadOnlyList<Project>> GetByManagerAsync(string managerId);
    Task<Project?> GetWithTasksAsync(Guid id);
    Task<IReadOnlyList<Project>> GetActiveProjectsAsync();
}
