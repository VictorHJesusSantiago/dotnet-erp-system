namespace ERP.Infrastructure.Services.Logging;

public interface IAuditLogService
{
    Task LogAsync(string action, string entityName, Guid entityId, string userId, object? oldValues = null, object? newValues = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLogEntry>> GetAuditLogsAsync(string entityName, Guid entityId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLogEntry>> GetUserAuditLogsAsync(string userId, DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<int> GetAuditLogCountAsync(string entityName, DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
