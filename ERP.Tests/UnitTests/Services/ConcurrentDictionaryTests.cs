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

public class ApiResponseAdvancedConcurrentDictionaryTests
{
    [Fact]
    public void ApiResponse_ConcurrentDictionary_Operations()
    {
        var dict = new System.Collections.Concurrent.ConcurrentDictionary<int, ApiResponse<int>>();
        Parallel.ForEach(Enumerable.Range(1, 100), i => dict.TryAdd(i, ApiResponse<int>.Ok(i)));
        dict.Count.Should().Be(100);
        dict[50].Data.Should().Be(50);
    }
}

public class PaginatedListAdvancedConcurrentDictionaryTests
{
    [Fact]
    public void PaginatedList_ConcurrentDictionary_Operations()
    {
        var dict = new System.Collections.Concurrent.ConcurrentDictionary<string, ProductListDto>();
        Parallel.ForEach(Enumerable.Range(1, 100), i => dict.TryAdd($"SKU{i:D4}", new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D4}", Name = $"Product {i}", UnitPrice = i * 10m
        }));
        dict.Count.Should().Be(100);
    }
}

public class ImportErrorAdvancedConcurrentDictionaryTests
{
    [Fact]
    public void ImportError_ConcurrentDictionary_Operations()
    {
        var dict = new System.Collections.Concurrent.ConcurrentDictionary<int, ImportError>();
        Parallel.ForEach(Enumerable.Range(1, 100), i => dict.TryAdd(i, new ImportError { RowNumber = i, Message = $"Error {i}" }));
        dict.Count.Should().Be(100);
    }
}

public class DashboardMetricAdvancedConcurrentDictionaryTests
{
    [Fact]
    public void DashboardMetric_ConcurrentDictionary_Operations()
    {
        var dict = new System.Collections.Concurrent.ConcurrentDictionary<string, DashboardMetricDto>();
        Parallel.ForEach(Enumerable.Range(1, 100), i => dict.TryAdd($"M{i}", new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }));
        dict.Count.Should().Be(100);
    }
}
