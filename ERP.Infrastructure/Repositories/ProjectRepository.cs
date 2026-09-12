using ERP.Domain.Entities.ProjectManagement;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Project?> GetByCodeAsync(string code) =>
        await _dbSet.FirstOrDefaultAsync(p => p.Code == code);
    public async Task<IReadOnlyList<Project>> GetByStatusAsync(ProjectStatus status) =>
        await _dbSet.Where(p => p.Status == status).ToListAsync();
    public async Task<IReadOnlyList<Project>> GetByManagerAsync(string managerId) =>
        await _dbSet.Where(p => p.ProjectManagerId == managerId).ToListAsync();
    public async Task<Project?> GetWithTasksAsync(Guid id) =>
        await _dbSet.Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == id);
    public async Task<IReadOnlyList<Project>> GetActiveProjectsAsync() =>
        await _dbSet.Where(p => p.Status == ProjectStatus.Active).ToListAsync();
}
