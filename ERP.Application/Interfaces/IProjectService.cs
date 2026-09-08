using ERP.Domain.Entities.ProjectManagement;

namespace ERP.Application.Interfaces;

public interface IProjectService
{
    Task<Project?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Project>> GetAllAsync();
    Task<Project> CreateAsync(Project project);
    Task UpdateAsync(Project project);
    Task DeleteAsync(Guid id);
    Task<Project?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Project>> GetActiveProjectsAsync();
}
