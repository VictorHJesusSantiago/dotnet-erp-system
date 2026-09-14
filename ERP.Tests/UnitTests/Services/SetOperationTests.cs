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

public class ApiResponseAdvancedSetOperationTests
{
    [Fact]
    public void Union_ApiResponses()
    {
        var responses1 = new List<ApiResponse<int>> { ApiResponse<int>.Ok(1), ApiResponse<int>.Ok(2) };
        var responses2 = new List<ApiResponse<int>> { ApiResponse<int>.Ok(2), ApiResponse<int>.Ok(3) };
        var union = responses1.Union(responses2).ToList();
        union.Should().HaveCount(3);
    }

    [Fact]
    public void Intersect_ApiResponses()
    {
        var responses1 = new List<ApiResponse<int>> { ApiResponse<int>.Ok(1), ApiResponse<int>.Ok(2) };
        var responses2 = new List<ApiResponse<int>> { ApiResponse<int>.Ok(2), ApiResponse<int>.Ok(3) };
        var intersect = responses1.Intersect(responses2).ToList();
        intersect.Should().HaveCount(1);
    }
}

public class PaginatedListAdvancedSetOperationTests
{
    [Fact]
    public void Union_PaginatedList_Items()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(4, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        var union = result1.Items.Union(result2.Items).ToList();
        union.Should().HaveCount(8);
    }

    [Fact]
    public void Except_PaginatedList_Items()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(3, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        var except = result1.Items.Except(result2.Items).ToList();
        except.Should().HaveCount(2);
    }
}

public class ChartDataAdvancedSetOperationTests
{
    [Fact]
    public void Union_ChartData_Datasets()
    {
        var chart1 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000 } } }
        };
        var chart2 = new ChartDataDto
        {
            Labels = new List<string> { "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Expenses", Data = new List<decimal> { 80000, 90000 } } }
        };
        var unionLabels = chart1.Labels.Union(chart2.Labels).ToList();
        unionLabels.Should().HaveCount(4);
    }
}

public class ImportErrorAdvancedSetOperationTests
{
    [Fact]
    public void Union_ImportErrors()
    {
        var errors1 = new List<ImportError> { new() { RowNumber = 1, Message = "Error 1" }, new() { RowNumber = 2, Message = "Error 2" } };
        var errors2 = new List<ImportError> { new() { RowNumber = 2, Message = "Error 2" }, new() { RowNumber = 3, Message = "Error 3" } };
        var union = errors1.Union(errors2).ToList();
        union.Should().HaveCount(3);
    }

    [Fact]
    public void Except_ImportErrors()
    {
        var errors1 = new List<ImportError> { new() { RowNumber = 1, Message = "Error 1" }, new() { RowNumber = 2, Message = "Error 2" } };
        var errors2 = new List<ImportError> { new() { RowNumber = 2, Message = "Error 2" }, new() { RowNumber = 3, Message = "Error 3" } };
        var except = errors1.Except(errors2).ToList();
        except.Should().HaveCount(1);
    }
}

public class DashboardMetricAdvancedSetOperationTests
{
    [Fact]
    public void Union_DashboardMetrics()
    {
        var metrics1 = new List<DashboardMetricDto> { new() { Title = "Revenue", Value = 100000m } };
        var metrics2 = new List<DashboardMetricDto> { new() { Title = "Expenses", Value = 80000m } };
        var union = metrics1.Union(metrics2).ToList();
        union.Should().HaveCount(2);
    }

    [Fact]
    public void Except_DashboardMetrics()
    {
        var metrics1 = new List<DashboardMetricDto> { new() { Title = "Revenue", Value = 100000m }, new() { Title = "Expenses", Value = 80000m } };
        var metrics2 = new List<DashboardMetricDto> { new() { Title = "Expenses", Value = 80000m } };
        var except = metrics1.Except(metrics2).ToList();
        except.Should().HaveCount(1);
    }
}
