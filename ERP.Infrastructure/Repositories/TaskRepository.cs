using ERP.Domain.Entities.ProjectManagement;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class TaskRepository : Repository<ProjectManagement.Task>, ITaskRepository
{
    public TaskRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<ProjectManagement.Task>> GetByProjectAsync(Guid projectId) =>
        await _dbSet.Where(t => t.ProjectId == projectId).ToListAsync();
    public async Task<IReadOnlyList<ProjectManagement.Task>> GetByAssigneeAsync(string assigneeId) =>
        await _dbSet.Where(t => t.AssignedTo == assigneeId).ToListAsync();
    public async Task<IReadOnlyList<ProjectManagement.Task>> GetByStatusAsync(TaskStatus status) =>
        await _dbSet.Where(t => t.Status == status).ToListAsync();
    public async Task<ProjectManagement.Task?> GetWithDependenciesAsync(Guid id) =>
        await _dbSet.Include(t => t.Dependencies).Include(t => t.DependentOn).FirstOrDefaultAsync(t => t.Id == id);
}
