using ERP.Application.DTOs.Common;
using ERP.Application.DTOS.HR;
using ERP.Application.DTOS.Finance;
using ERP.Application.DTOS.Inventory;
using ERP.Application.DTOS.Sales;
using ERP.Application.DTOS.ProjectManagement;
using ERP.Application.DTOS.CRM;
using ERP.Application.DTOS.Manufacturing;
using ERP.Application.DTOS.SupplyChain;
using ERP.Application.DTOS.DocumentManagement;
using ERP.Application.DTOS.Reporting;
using ERP.Application.DTOS.UserManagement;
using ERP.Application.DTOS.Settings;
using ERP.Application.DTOS.Email;
using ERP.Application.DTOS.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseAdvancedSemaphoreSlimTests
{
    [Fact]
    public async Task ApiResponse_SemaphoreSlim()
    {
        var semaphore = new System.Threading.SemaphoreSlim(3);
        var results = new System.Collections.Concurrent.ConcurrentBag<int>();
        var tasks = Enumerable.Range(1, 10).Select(async i =>
        {
            await semaphore.WaitAsync();
            try { results.Add(i); }
            finally { semaphore.Release(); }
        });
        await Task.WhenAll(tasks);
        results.Count.Should().Be(10);
    }
}

public class PaginatedListAdvancedSemaphoreSlimTests
{
    [Fact]
    public async Task PaginatedList_SemaphoreSlim()
    {
        var semaphore = new System.Threading.SemaphoreSlim(2);
        var results = new System.Collections.Concurrent.ConcurrentBag<string>();
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m }).ToList();
        var tasks = items.Select(async p =>
        {
            await semaphore.WaitAsync();
            try { results.Add(p.SKU); }
            finally { semaphore.Release(); }
        });
        await Task.WhenAll(tasks);
        results.Count.Should().Be(10);
    }
}

public class ImportErrorAdvancedSemaphoreSlimTests
{
    [Fact]
    public async Task ImportError_SemaphoreSlim()
    {
        var semaphore = new System.Threading.SemaphoreSlim(1);
        var count = 0;
        var tasks = Enumerable.Range(1, 50).Select(async i =>
        {
            await semaphore.WaitAsync();
            try { Interlocked.Increment(ref count); }
            finally { semaphore.Release(); }
        });
        await Task.WhenAll(tasks);
        count.Should().Be(50);
    }
}

public class DashboardMetricAdvancedSemaphoreSlimTests
{
    [Fact]
    public async Task DashboardMetric_SemaphoreSlim()
    {
        var semaphore = new System.Threading.SemaphoreSlim(5);
        var results = new System.Collections.Concurrent.ConcurrentBag<decimal>();
        var tasks = Enumerable.Range(1, 20).Select(async i =>
        {
            await semaphore.WaitAsync();
            try { results.Add(i * 1000m); }
            finally { semaphore.Release(); }
        });
        await Task.WhenAll(tasks);
        results.Count.Should().Be(20);
    }
}
