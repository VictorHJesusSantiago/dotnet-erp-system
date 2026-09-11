using ERP.Domain.Entities.UserManagement;

namespace ERP.Domain.Interfaces;

public interface IAuditTrailRepository : IRepository<AuditTrail>
{
    Task<IReadOnlyList<AuditTrail>> GetByEntityAsync(string entityName, Guid entityId);
    Task<IReadOnlyList<AuditTrail>> GetByUserAsync(string userId);
    Task<IReadOnlyList<AuditTrail>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}
