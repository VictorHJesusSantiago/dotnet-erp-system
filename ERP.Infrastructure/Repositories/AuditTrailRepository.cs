using ERP.Domain.Entities.UserManagement;
using ERP.Domain.Interfaces;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories;

public class AuditTrailRepository : Repository<AuditTrail>, IAuditTrailRepository
{
    public AuditTrailRepository(ApplicationDbContext context) : base(context) { }
    public async Task<IReadOnlyList<AuditTrail>> GetByEntityAsync(string entityName, Guid entityId) =>
        await _dbSet.Where(a => a.EntityName == entityName && a.EntityId == entityId).ToListAsync();
    public async Task<IReadOnlyList<AuditTrail>> GetByUserAsync(string userId) =>
        await _dbSet.Where(a => a.UserId == userId).ToListAsync();
    public async Task<IReadOnlyList<AuditTrail>> GetByDateRangeAsync(DateTime startDate, DateTime endDate) =>
        await _dbSet.Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate).ToListAsync();
}
