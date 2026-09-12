using ERP.Domain.Entities.Reporting;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class DashboardRepository : Repository<Dashboard>, IDashboardRepository
{
    public DashboardRepository(ApplicationDbContext context) : base(context) { }
    public async Task<Dashboard?> GetDefaultDashboardAsync() =>
        await _dbSet.FirstOrDefaultAsync(d => d.IsDefault);
    public async Task<IReadOnlyList<Dashboard>> GetByOwnerAsync(string ownerId) =>
        await _dbSet.Where(d => d.OwnerId == ownerId).ToListAsync();
    public async Task<Dashboard?> GetWithWidgetsAsync(Guid id) =>
        await _dbSet.Include(d => d.Widgets).ThenInclude(w => w.Widget).FirstOrDefaultAsync(d => d.Id == id);
}
