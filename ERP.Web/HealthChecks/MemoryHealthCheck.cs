using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ERP.Web.HealthChecks;

public class MemoryHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var allocatedBytes = GC.GetTotalMemory(forceFullCollection: false);
        var data = new Dictionary<string, object> { { "AllocatedBytes", allocatedBytes } };
        var threshold = 1024L * 1024L * 1024L;
        if (allocatedBytes > threshold)
            return Task.FromResult(HealthCheckResult.Unhealthy("Memory usage is high.", data: data));
        return Task.FromResult(HealthCheckResult.Healthy("Memory usage is normal.", data: data));
    }
}
