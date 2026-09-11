using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Caching.Distributed;

namespace ERP.Infrastructure.Interceptors;

public class CachingInterceptor : SaveChangesInterceptor
{
    private readonly IDistributedCache _cache;

    public CachingInterceptor(IDistributedCache cache)
    {
        _cache = cache;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            var entityTypeNames = eventData.Context.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified || e.State == EntityState.Added || e.State == EntityState.Deleted)
                .Select(e => e.Entity.GetType().Name)
                .Distinct()
                .ToList();

            foreach (var entityName in entityTypeNames)
            {
                _cache.Remove($"list_{entityName}");
                _cache.Remove($"query_{entityName}");
            }
        }

        return ValueTask.FromResult(result);
    }
}
