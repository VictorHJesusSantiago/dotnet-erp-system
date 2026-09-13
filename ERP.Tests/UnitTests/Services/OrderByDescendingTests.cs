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

public class ApiResponseAdvancedOrderByDescendingTests
{
    [Fact]
    public void OrderByDescending_ApiResponses()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(30),
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20)
        };
        var sorted = responses.OrderByDescending(r => r.Data).ToList();
        sorted[0].Data.Should().Be(30);
        sorted[1].Data.Should().Be(20);
        sorted[2].Data.Should().Be(10);
    }
}

public class PaginatedListAdvancedOrderByDescendingTests
{
    [Fact]
    public void OrderByDescending_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var sorted = result.Items.OrderByDescending(p => p.UnitPrice).ToList();
        sorted[0].UnitPrice.Should().Be(100m);
        sorted[9].UnitPrice.Should().Be(10m);
    }
}

public class ChartDataAdvancedOrderByDescendingTests
{
    [Fact]
    public void OrderByDescending_ChartData_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000 } },
                new() { Label = "Expenses", Data = new List<decimal> { 80000, 90000 } },
                new() { Label = "Profit", Data = new List<decimal> { 20000, 30000 } }
            }
        };
        var sorted = chart.Datasets.OrderByDescending(d => d.Data.Sum()).ToList();
        sorted[0].Label.Should().Be("Revenue");
        sorted[2].Label.Should().Be("Profit");
    }
}

public class ImportErrorAdvancedOrderByDescendingTests
{
    [Fact]
    public void OrderByDescending_ImportErrors()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 50, Message = "Error 50" },
            new() { RowNumber = 10, Message = "Error 10" },
            new() { RowNumber = 30, Message = "Error 30" }
        };
        var sorted = errors.OrderByDescending(e => e.RowNumber).ToList();
        sorted[0].RowNumber.Should().Be(50);
        sorted[2].RowNumber.Should().Be(10);
    }
}

public class DashboardMetricAdvancedOrderByDescendingTests
{
    [Fact]
    public void OrderByDescending_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        var sorted = metrics.OrderByDescending(m => m.Value).ToList();
        sorted[0].Title.Should().Be("Revenue");
        sorted[2].Title.Should().Be("Profit");
    }
}
