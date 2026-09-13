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

public class ApiResponseAdvancedAsyncTests
{
    [Fact]
    public async Task ApiResponse_Async_ForEach()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var results = new System.Collections.Concurrent.ConcurrentBag<int>();
        await Task.WhenAll(responses.Select(r => Task.Run(() => results.Add(r.Data))));
        results.Should().HaveCount(5);
    }

    [Fact]
    public async Task ApiResponse_Async_Select()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var tasks = responses.Select(r => Task.FromResult(r.Data * 10)).ToList();
        var results = await Task.WhenAll(tasks);
        results.Should().HaveCount(5);
        results[0].Should().Be(10);
    }
}

public class PaginatedListAdvancedAsyncTests
{
    [Fact]
    public async Task PaginatedList_Async_Select()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var tasks = result.Items.Select(p => Task.FromResult(p.Name)).ToList();
        var names = await Task.WhenAll(tasks);
        names.Should().HaveCount(10);
    }
}

public class ImportErrorAdvancedAsyncTests
{
    [Fact]
    public async Task ImportError_Async_Select()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var tasks = errors.Select(e => Task.FromResult(e.Message)).ToList();
        var messages = await Task.WhenAll(tasks);
        messages.Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedAsyncTests
{
    [Fact]
    public async Task DashboardMetric_Async_Select()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var tasks = metrics.Select(m => Task.FromResult(m.Value)).ToList();
        var values = await Task.WhenAll(tasks);
        values.Should().HaveCount(5);
        values[0].Should().Be(1000m);
    }
}
