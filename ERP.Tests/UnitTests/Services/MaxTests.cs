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

public class ApiResponseAdvancedMaxTestsFromMaxTests
{
    [Fact]
    public void Max_ApiResponses()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(30),
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20)
        };
        var max = responses.Max(r => r.Data);
        max.Should().Be(30);
    }

    [Fact]
    public void Max_ApiResponse_Should_Be_Correct()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(30),
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20)
        };
        var maxResponse = responses.MaxBy(r => r.Data);
        maxResponse.Data.Should().Be(30);
    }
}

public class PaginatedListAdvancedMaxTestsFromMaxTests
{
    [Fact]
    public void Max_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var max = result.Items.Max(p => p.UnitPrice);
        max.Should().Be(100m);
    }
}

public class ChartDataAdvancedMaxTests
{
    [Fact]
    public void Max_ChartData_Data()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var max = chart.Datasets[0].Data.Max();
        max.Should().Be(150000m);
    }
}

public class ImportErrorAdvancedMaxTestsFromMaxTests
{
    [Fact]
    public void Max_ImportErrors()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 50, Message = "Error 50" },
            new() { RowNumber = 10, Message = "Error 10" },
            new() { RowNumber = 30, Message = "Error 30" }
        };
        var max = errors.Max(e => e.RowNumber);
        max.Should().Be(50);
    }
}

public class DashboardMetricAdvancedMaxTestsFromMaxTests
{
    [Fact]
    public void Max_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        var max = metrics.Max(m => m.Value);
        max.Should().Be(100000m);
    }
}
