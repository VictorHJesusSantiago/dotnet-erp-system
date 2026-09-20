using ProjectEntity = ERP.Domain.Entities.ProjectManagement.Project;

namespace ERP.Application.Interfaces;

public interface IProjectService
{
    System.Threading.Tasks.Task<ProjectEntity?> GetByIdAsync(Guid id);
    System.Threading.Tasks.Task<IReadOnlyList<ProjectEntity>> GetAllAsync();
    System.Threading.Tasks.Task<ProjectEntity> CreateAsync(ProjectEntity project);
    System.Threading.Tasks.Task UpdateAsync(ProjectEntity project);
    System.Threading.Tasks.Task DeleteAsync(Guid id);
    System.Threading.Tasks.Task<ProjectEntity?> GetByCodeAsync(string code);
    System.Threading.Tasks.Task<IReadOnlyList<ProjectEntity>> GetActiveProjectsAsync();
}
