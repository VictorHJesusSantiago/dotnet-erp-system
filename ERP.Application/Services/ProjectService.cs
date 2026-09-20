using ERP.Application.Interfaces;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;
using ProjectEntity = ERP.Domain.Entities.ProjectManagement.Project;

namespace ERP.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    public ProjectService(IProjectRepository projectRepository) => _projectRepository = projectRepository;
    public async System.Threading.Tasks.Task<ProjectEntity?> GetByIdAsync(Guid id) => await _projectRepository.GetByIdAsync(id);
    public async System.Threading.Tasks.Task<IReadOnlyList<ProjectEntity>> GetAllAsync() => await _projectRepository.GetAllAsync();
    public async System.Threading.Tasks.Task<ProjectEntity> CreateAsync(ProjectEntity project)
    {
        var result = await _projectRepository.AddAsync(project);
        result.AddDomainEvent(new ProjectCreatedEvent(result));
        return result;
    }
    public async System.Threading.Tasks.Task UpdateAsync(ProjectEntity project) => await _projectRepository.UpdateAsync(project);
    public async System.Threading.Tasks.Task DeleteAsync(Guid id) => await _projectRepository.DeleteAsync(id);
    public async System.Threading.Tasks.Task<ProjectEntity?> GetByCodeAsync(string code) => await _projectRepository.GetByCodeAsync(code);
    public async System.Threading.Tasks.Task<IReadOnlyList<ProjectEntity>> GetActiveProjectsAsync() => await _projectRepository.GetActiveProjectsAsync();
}
