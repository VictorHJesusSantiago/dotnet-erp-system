using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.Search;

public class SearchService : ISearchService
{
    private readonly ILogger<SearchService> _logger;

    public SearchService(ILogger<SearchService> logger)
    {
        _logger = logger;
    }

    public async Task<SearchResult<T>> SearchAsync<T>(string query, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) where T : class
    {
        _logger.LogInformation("Searching for {Query} in {Type}", query, typeof(T).Name);
        return await Task.FromResult(new SearchResult<T>
        {
            Items = new List<T>(),
            TotalCount = 0,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task ReindexAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Reindexing search index");
        await Task.CompletedTask;
    }

    public async Task<int> GetIndexCountAsync(CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(0);
    }
}

public class SearchResult<T> where T : class
{
    public IReadOnlyList<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public interface ISearchService
{
    Task<SearchResult<T>> SearchAsync<T>(string query, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) where T : class;
    Task ReindexAsync(CancellationToken cancellationToken = default);
    Task<int> GetIndexCountAsync(CancellationToken cancellationToken = default);
}
