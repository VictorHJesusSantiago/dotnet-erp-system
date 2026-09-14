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

public class ApiResponseAdvancedToDictionaryTests
{
    [Fact]
    public void ToDictionary_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var dict = responses.ToDictionary(r => r.Data * 10, r => r.Data);
        dict.Should().HaveCount(5);
        dict[30].Should().Be(3);
    }
}

public class PaginatedListAdvancedToDictionaryTests
{
    [Fact]
    public void ToDictionary_PaginatedList()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var dict = result.Items.ToDictionary(p => p.SKU, p => p.UnitPrice);
        dict.Should().HaveCount(5);
        dict["SKU003"].Should().Be(30m);
    }
}

public class ImportErrorAdvancedToDictionaryTests
{
    [Fact]
    public void ToDictionary_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var dict = errors.ToDictionary(e => e.RowNumber, e => e.Message);
        dict.Should().HaveCount(5);
        dict[30].Should().Be("Error 3");
    }
}

public class DashboardMetricAdvancedToDictionaryTests
{
    [Fact]
    public void ToDictionary_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var dict = metrics.ToDictionary(m => m.Title, m => m.Value);
        dict.Should().HaveCount(5);
        dict["Metric3"].Should().Be(3000m);
    }
}
