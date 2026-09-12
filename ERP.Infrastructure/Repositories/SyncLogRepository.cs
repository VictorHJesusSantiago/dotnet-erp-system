using ERP.Domain.Entities.Integration;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class SyncLogRepository : Repository<SyncLog>, ISyncLogRepository
{
    public SyncLogRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<SyncLog>> GetByExternalSystemAsync(Guid externalSystemId) =>
        await _dbSet.Where(s => s.ExternalSystemId == externalSystemId).OrderByDescending(s => s.StartTime).ToListAsync();
    public async Task<IReadOnlyList<SyncLog>> GetByStatusAsync(SyncStatus status) =>
        await _dbSet.Where(s => s.Status == status).ToListAsync();
    public async Task<SyncLog?> GetLatestBySystemAsync(Guid externalSystemId, string entityType) =>
        await _dbSet.Where(s => s.ExternalSystemId == externalSystemId && s.EntityType == entityType).OrderByDescending(s => s.StartTime).FirstOrDefaultAsync();
}
