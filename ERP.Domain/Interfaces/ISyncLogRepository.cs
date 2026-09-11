using ERP.Domain.Entities.Integration;

namespace ERP.Domain.Interfaces;

public interface ISyncLogRepository : IRepository<SyncLog>
{
    Task<IReadOnlyList<SyncLog>> GetByExternalSystemAsync(Guid externalSystemId);
    Task<IReadOnlyList<SyncLog>> GetByStatusAsync(SyncStatus status);
    Task<SyncLog?> GetLatestBySystemAsync(Guid externalSystemId, string entityType);
}
