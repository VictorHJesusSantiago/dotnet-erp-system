using System.Data;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Interceptors;

public class TransactionInterceptor : DbConnectionInterceptor
{
    private readonly ILogger<TransactionInterceptor> _logger;

    public TransactionInterceptor(ILogger<TransactionInterceptor> logger)
    {
        _logger = logger;
    }

    public override InterceptionResult<int> ConnectionOpened(
        DbConnection connection, ConnectionEndEventData eventData, InterceptionResult<int> result)
    {
        _logger.LogDebug("Database connection opened: {ConnectionId}", connection.ClientConnectionId);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> ConnectionOpenedAsync(
        DbConnection connection, ConnectionEndEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Database connection opened async: {ConnectionId}", connection.ClientConnectionId);
        return ValueTask.FromResult(result);
    }

    public override void ConnectionClosed(DbConnection connection, ConnectionEndEventData eventData)
    {
        _logger.LogDebug("Database connection closed: {ConnectionId}", connection.ClientConnectionId);
    }

    public override ValueTask ConnectionClosedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Database connection closed async: {ConnectionId}", connection.ClientConnectionId);
        return ValueTask.CompletedTask;
    }
}
