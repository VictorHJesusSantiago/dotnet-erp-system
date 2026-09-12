using ERP.Domain.Entities.CRM;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class OpportunityRepository : Repository<Opportunity>, IOpportunityRepository
{
    public OpportunityRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<Opportunity>> GetByStageAsync(OpportunityStage stage) =>
        await _dbSet.Where(o => o.Stage == stage).ToListAsync();
    public async Task<IReadOnlyList<Opportunity>> GetByAssignedToAsync(string assignedTo) =>
        await _dbSet.Where(o => o.AssignedTo == assignedTo).ToListAsync();
    public async Task<IReadOnlyList<Opportunity>> GetByDateRangeAsync(DateTime startDate, DateTime endDate) =>
        await _dbSet.Where(o => o.ExpectedCloseDate >= startDate && o.ExpectedCloseDate <= endDate).ToListAsync();
    public async Task<Opportunity?> GetWithActivitiesAsync(Guid id) =>
        await _dbSet.Include(o => o.Activities).FirstOrDefaultAsync(o => o.Id == id);
}
