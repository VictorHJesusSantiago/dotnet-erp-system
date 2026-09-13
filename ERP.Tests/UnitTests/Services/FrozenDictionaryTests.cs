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

public class ApiResponseAdvancedFrozenDictionaryTests
{
    [Fact]
    public void ApiResponse_FrozenDictionary()
    {
        var dict = Enumerable.Range(1, 5).ToFrozenDictionary(i => i, i => ApiResponse<int>.Ok(i));
        dict.Count.Should().Be(5);
        dict[3].Data.Should().Be(3);
    }
}

public class PaginatedListAdvancedFrozenDictionaryTests
{
    [Fact]
    public void PaginatedList_FrozenDictionary()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var dict = items.ToFrozenDictionary(p => p.SKU, p => p.Name);
        dict.Count.Should().Be(5);
        dict["SKU003"].Should().Be("Product 3");
    }
}

public class ImportErrorAdvancedFrozenDictionaryTests
{
    [Fact]
    public void ImportError_FrozenDictionary()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var dict = errors.ToFrozenDictionary(e => e.RowNumber, e => e.Message);
        dict.Count.Should().Be(5);
        dict[30].Should().Be("Error 3");
    }
}

public class DashboardMetricAdvancedFrozenDictionaryTests
{
    [Fact]
    public void DashboardMetric_FrozenDictionary()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var dict = metrics.ToFrozenDictionary(m => m.Title, m => m.Value);
        dict.Count.Should().Be(5);
        dict["Metric4"].Should().Be(4000m);
    }
}
