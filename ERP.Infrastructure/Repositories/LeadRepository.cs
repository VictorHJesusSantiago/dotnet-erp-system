using ERP.Domain.Entities.CRM;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class LeadRepository : Repository<Lead>, ILeadRepository
{
    public LeadRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<Lead>> GetByStatusAsync(LeadStatus status) =>
        await _dbSet.Where(l => l.Status == status).ToListAsync();
    public async Task<IReadOnlyList<Lead>> GetByAssignedToAsync(string assignedTo) =>
        await _dbSet.Where(l => l.AssignedTo == assignedTo).ToListAsync();
    public async Task<IReadOnlyList<Lead>> GetBySourceAsync(LeadSource source) =>
        await _dbSet.Where(l => l.Source == source).ToListAsync();
    public async Task<Lead?> GetWithActivitiesAsync(Guid id) =>
        await _dbSet.Include(l => l.Activities).FirstOrDefaultAsync(l => l.Id == id);
}
