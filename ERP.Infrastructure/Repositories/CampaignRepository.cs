using ERP.Domain.Entities.CRM;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class CampaignRepository : Repository<Campaign>, ICampaignRepository
{
    public CampaignRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<Campaign>> GetByStatusAsync(CampaignStatus status) =>
        await _dbSet.Where(c => c.Status == status).ToListAsync();
    public async Task<IReadOnlyList<Campaign>> GetActiveCampaignsAsync() =>
        await _dbSet.Where(c => c.Status == CampaignStatus.Active).ToListAsync();
    public async Task<Campaign?> GetWithLeadsAsync(Guid id) =>
        await _dbSet.Include(c => c.Leads).FirstOrDefaultAsync(c => c.Id == id);
}
