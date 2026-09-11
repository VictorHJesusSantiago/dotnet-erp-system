using System.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Interceptors;

public class PerformanceInterceptor : SaveChangesInterceptor
{
    private readonly ILogger<PerformanceInterceptor> _logger;
    private readonly long _thresholdMs;
    private Stopwatch? _stopwatch;

    public PerformanceInterceptor(ILogger<PerformanceInterceptor> logger, long thresholdMs = 500)
    {
        _logger = logger;
        _thresholdMs = thresholdMs;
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

        if (elapsed > _thresholdMs)
        {
            _logger.LogWarning(
                "Performance threshold exceeded saving {Count} entities in {ElapsedMs}ms (threshold: {ThresholdMs}ms)",
                result, elapsed, _thresholdMs);
        }

        return ValueTask.FromResult(result);
    }
}
