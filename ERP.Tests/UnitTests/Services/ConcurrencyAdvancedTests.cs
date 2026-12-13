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

public class ApiResponseAdvancedConcurrencyTestsFromConcurrencyAdvancedTests
{
    [Fact]
    public void ApiResponse_ConcurrentAccess()
    {
        var responses = Enumerable.Range(1, 100).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var results = new System.Collections.Concurrent.ConcurrentBag<int>();
        Parallel.ForEach(responses, r => results.Add(r.Data));
        results.Should().HaveCount(100);
    }
}

public class PaginatedListAdvancedConcurrencyTestsFromConcurrencyAdvancedTests
{
    [Fact]
    public void PaginatedList_ConcurrentAccess()
    {
        var items = Enumerable.Range(1, 100).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 100, 1, 10);
        var results = new System.Collections.Concurrent.ConcurrentBag<string>();
        Parallel.ForEach(result.Items, p => results.Add(p.SKU));
        results.Should().HaveCount(100);
    }
}

public class ImportErrorAdvancedConcurrencyTests
{
    [Fact]
    public void ImportError_ConcurrentAccess()
    {
        var errors = Enumerable.Range(1, 100).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var results = new System.Collections.Concurrent.ConcurrentBag<int>();
        Parallel.ForEach(errors, e => results.Add(e.RowNumber));
        results.Should().HaveCount(100);
    }
}

public class DashboardMetricAdvancedConcurrencyTests
{
    [Fact]
    public void DashboardMetric_ConcurrentAccess()
    {
        var metrics = Enumerable.Range(1, 100).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var results = new System.Collections.Concurrent.ConcurrentBag<decimal>();
        Parallel.ForEach(metrics, m => results.Add(m.Value));
        results.Should().HaveCount(100);
    }
}
