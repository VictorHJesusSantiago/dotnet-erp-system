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

public class ApiResponseAdvancedSelectTests
{
    [Fact]
    public void Select_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var projected = responses.Select(r => r.Data * 10).ToList();
        projected.Should().HaveCount(5);
        projected[0].Should().Be(10);
        projected[4].Should().Be(50);
    }

    [Fact]
    public void Select_ApiResponse_With_Index()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var projected = responses.Select((r, index) => new { Index = index, Value = r.Data }).ToList();
        projected[2].Index.Should().Be(2);
        projected[2].Value.Should().Be(3);
    }
}

public class PaginatedListAdvancedSelectTests
{
    [Fact]
    public void Select_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var names = result.Items.Select(p => p.Name).ToList();
        names.Should().HaveCount(10);
        names[0].Should().Be("Product 1");
    }
}

public class ImportErrorAdvancedSelectTests
{
    [Fact]
    public void Select_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var messages = errors.Select(e => e.Message).ToList();
        messages.Should().HaveCount(5);
        messages[0].Should().Be("Error 1");
    }
}

public class DashboardMetricAdvancedSelectTests
{
    [Fact]
    public void Select_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var titles = metrics.Select(m => m.Title).ToList();
        titles.Should().HaveCount(5);
        titles[0].Should().Be("Metric1");
    }
}
