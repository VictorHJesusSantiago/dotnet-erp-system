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

public class ApiResponseAdvancedMinTestsFromMinTests
{
    [Fact]
    public void Min_ApiResponses()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(30),
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20)
        };
        var min = responses.Min(r => r.Data);
        min.Should().Be(10);
    }

    [Fact]
    public void Min_ApiResponse_Should_Be_Correct()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(30),
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20)
        };
        var minResponse = responses.MinBy(r => r.Data);
        minResponse.Data.Should().Be(10);
    }
}

public class PaginatedListAdvancedMinTestsFromMinTests
{
    [Fact]
    public void Min_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var min = result.Items.Min(p => p.UnitPrice);
        min.Should().Be(10m);
    }
}

public class ChartDataAdvancedMinTests
{
    [Fact]
    public void Min_ChartData_Data()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var min = chart.Datasets[0].Data.Min();
        min.Should().Be(100000m);
    }
}

public class ImportErrorAdvancedMinTestsFromMinTests
{
    [Fact]
    public void Min_ImportErrors()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 50, Message = "Error 50" },
            new() { RowNumber = 10, Message = "Error 10" },
            new() { RowNumber = 30, Message = "Error 30" }
        };
        var min = errors.Min(e => e.RowNumber);
        min.Should().Be(10);
    }
}

public class DashboardMetricAdvancedMinTestsFromMinTests
{
    [Fact]
    public void Min_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        var min = metrics.Min(m => m.Value);
        min.Should().Be(20000m);
    }
}
