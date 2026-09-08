using ERP.Application.Interfaces;
using ERP.Domain.Entities.ProjectManagement;
using ERP.Domain.Events;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    public ProjectService(IProjectRepository projectRepository) => _projectRepository = projectRepository;
    public async Task<Project?> GetByIdAsync(Guid id) => await _projectRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<Project>> GetAllAsync() => await _projectRepository.GetAllAsync();
    public async Task<Project> CreateAsync(Project project)
    {
        var result = await _projectRepository.AddAsync(project);
        result.AddDomainEvent(new ProjectCreatedEvent(result));
        return result;
    }
    public async Task UpdateAsync(Project project) => await _projectRepository.UpdateAsync(project);
    public async Task DeleteAsync(Guid id) => await _projectRepository.DeleteAsync(id);
    public async Task<Project?> GetByCodeAsync(string code) => await _projectRepository.GetByCodeAsync(code);
    public async Task<IReadOnlyList<Project>> GetActiveProjectsAsync() => await _projectRepository.GetActiveProjectsAsync();
}
