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

public class ApiResponseAdvancedElementAtTests
{
    [Fact]
    public void ElementAt_ApiResponses()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20),
            ApiResponse<int>.Ok(30)
        };
        responses.ElementAt(1).Data.Should().Be(20);
    }

    [Fact]
    public void First_ApiResponse_Should_Be_Correct()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20)
        };
        responses.First().Data.Should().Be(10);
    }

    [Fact]
    public void Last_ApiResponse_Should_Be_Correct()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20)
        };
        responses.Last().Data.Should().Be(20);
    }

    [Fact]
    public void Single_ApiResponse_Should_Be_Correct()
    {
        var responses = new List<ApiResponse<int>> { ApiResponse<int>.Ok(42) };
        responses.Single().Data.Should().Be(42);
    }
}

public class PaginatedListAdvancedElementAtTests
{
    [Fact]
    public void ElementAt_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.ElementAt(4).SKU.Should().Be("SKU005");
    }

    [Fact]
    public void First_PaginatedList_Item_Should_Be_Correct()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.First().SKU.Should().Be("SKU001");
    }

    [Fact]
    public void Last_PaginatedList_Item_Should_Be_Correct()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.Last().SKU.Should().Be("SKU010");
    }
}

public class ChartDataAdvancedElementAtTests
{
    [Fact]
    public void ElementAt_ChartData_Labels()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        chart.Labels.ElementAt(2).Should().Be("Q3");
    }

    [Fact]
    public void First_ChartData_Label_Should_Be_Correct()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        chart.Labels.First().Should().Be("Q1");
    }
}

public class ImportErrorAdvancedElementAtTests
{
    [Fact]
    public void ElementAt_ImportErrors()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 1, Message = "Error 1" },
            new() { RowNumber = 2, Message = "Error 2" },
            new() { RowNumber = 3, Message = "Error 3" }
        };
        errors.ElementAt(1).RowNumber.Should().Be(2);
    }
}

public class DashboardMetricAdvancedElementAtTests
{
    [Fact]
    public void ElementAt_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        metrics.ElementAt(2).Title.Should().Be("Profit");
    }
}
