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

public class ApiResponseAdvancedAggregationTests
{
    [Fact]
    public void Sum_ApiResponse_Data()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20),
            ApiResponse<int>.Ok(30)
        };
        var sum = responses.Where(r => r.Success).Sum(r => r.Data);
        sum.Should().Be(60);
    }

    [Fact]
    public void Average_ApiResponse_Data()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20),
            ApiResponse<int>.Ok(30)
        };
        var avg = responses.Where(r => r.Success).Average(r => r.Data);
        avg.Should().Be(20);
    }
}

public class PaginatedListAdvancedAggregationTests
{
    [Fact]
    public void Sum_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var sum = result.Items.Sum(p => p.UnitPrice);
        sum.Should().Be(550m);
    }

    [Fact]
    public void Average_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var avg = result.Items.Average(p => p.UnitPrice);
        avg.Should().Be(55m);
    }
}

public class ChartDataAdvancedAggregationTests
{
    [Fact]
    public void Sum_ChartData_Dataset()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var sum = chart.Datasets[0].Data.Sum();
        sum.Should().Be(485000m);
    }

    [Fact]
    public void Average_ChartData_Dataset()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var avg = chart.Datasets[0].Data.Average();
        avg.Should().Be(121250m);
    }
}

public class ImportErrorAdvancedAggregationTests
{
    [Fact]
    public void Count_ImportErrors_By_Column()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 1, Column = "Email", Message = "Invalid email" },
            new() { RowNumber = 2, Column = "Phone", Message = "Invalid phone" },
            new() { RowNumber = 3, Column = "Email", Message = "Required" },
            new() { RowNumber = 4, Column = "Amount", Message = "Must be positive" },
            new() { RowNumber = 5, Column = "Email", Message = "Invalid format" }
        };
        var emailErrorCount = errors.Count(e => e.Column == "Email");
        emailErrorCount.Should().Be(3);
    }
}

public class DashboardMetricAdvancedAggregationTests
{
    [Fact]
    public void Sum_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        var sum = metrics.Sum(m => m.Value);
        sum.Should().Be(200000m);
    }

    [Fact]
    public void Average_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        var avg = metrics.Average(m => m.Value);
        avg.Should().Be(66666.666666666666666666666667m);
    }
}
