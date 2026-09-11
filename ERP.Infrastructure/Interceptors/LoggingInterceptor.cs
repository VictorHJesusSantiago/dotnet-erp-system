using System.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Interceptors;

public class LoggingInterceptor : SaveChangesInterceptor
{
    private readonly ILogger<LoggingInterceptor> _logger;
    private Stopwatch? _stopwatch;

    public LoggingInterceptor(ILogger<LoggingInterceptor> logger)
    {
        _logger = logger;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        _stopwatch = Stopwatch.StartNew();
        return ValueTask.FromResult(result);
    }

    public override ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        _stopwatch?.Stop();
        var elapsed = _stopwatch?.ElapsedMilliseconds ?? 0;

        if (elapsed > 1000)
        {
            _logger.LogWarning("Slow save operation detected: {ElapsedMs}ms, {EntityCount} entities affected",
                elapsed, result);
        }

        return ValueTask.FromResult(result);
    }
}
