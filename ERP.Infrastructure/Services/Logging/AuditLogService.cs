using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.Logging;

public class AuditLogService : IAuditLogService
{
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(ILogger<AuditLogService> logger)
    {
        _logger = logger;
    }

    public async Task LogAsync(string action, string entityName, Guid entityId, string userId, object? oldValues = null, object? newValues = null, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Audit: {Action} on {EntityName} ({EntityId}) by {UserId}", action, entityName, entityId, userId);
        await Task.CompletedTask;
    }

    public async Task<IReadOnlyList<AuditLogEntry>> GetAuditLogsAsync(string entityName, Guid entityId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving audit logs for {EntityName} ({EntityId})", entityName, entityId);
        return await Task.FromResult<IReadOnlyList<AuditLogEntry>>(new List<AuditLogEntry>());
    }

    public async Task<IReadOnlyList<AuditLogEntry>> GetUserAuditLogsAsync(string userId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving audit logs for user {UserId} from {From} to {To}", userId, from, to);
        return await Task.FromResult<IReadOnlyList<AuditLogEntry>>(new List<AuditLogEntry>());
    }

    public async Task<int> GetAuditLogCountAsync(string entityName, DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(0);
    }
}

public class AuditLogEntry
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime Timestamp { get; set; }
}
