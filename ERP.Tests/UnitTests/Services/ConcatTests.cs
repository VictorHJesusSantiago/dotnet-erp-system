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

public class ApiResponseAdvancedConcatTestsFromConcatTests
{
    [Fact]
    public void Concat_ApiResponses()
    {
        var responses1 = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var responses2 = Enumerable.Range(6, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var concatenated = responses1.Concat(responses2).ToList();
        concatenated.Should().HaveCount(10);
        concatenated[0].Data.Should().Be(1);
        concatenated[9].Data.Should().Be(10);
    }
}

public class PaginatedListAdvancedConcatTestsFromConcatTests
{
    [Fact]
    public void Concat_PaginatedList_Items()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(6, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        var concatenated = result1.Items.Concat(result2.Items).ToList();
        concatenated.Should().HaveCount(10);
    }
}

public class ChartDataAdvancedConcatTests
{
    [Fact]
    public void Concat_ChartData_Labels()
    {
        var chart1 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000 } } }
        };
        var chart2 = new ChartDataDto
        {
            Labels = new List<string> { "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 115000, 150000 } } }
        };
        var concatenated = chart1.Labels.Concat(chart2.Labels).ToList();
        concatenated.Should().HaveCount(4);
    }

    [Fact]
    public void Concat_ChartData_Datasets()
    {
        var chart1 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000 } } }
        };
        var chart2 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Expenses", Data = new List<decimal> { 80000, 90000 } } }
        };
        var concatenated = chart1.Datasets.Concat(chart2.Datasets).ToList();
        concatenated.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedConcatTestsFromConcatTests
{
    [Fact]
    public void Concat_ImportErrors()
    {
        var errors1 = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var errors2 = Enumerable.Range(6, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var concatenated = errors1.Concat(errors2).ToList();
        concatenated.Should().HaveCount(10);
    }
}

public class DashboardMetricAdvancedConcatTestsFromConcatTests
{
    [Fact]
    public void Concat_DashboardMetrics()
    {
        var metrics1 = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var metrics2 = Enumerable.Range(4, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var concatenated = metrics1.Concat(metrics2).ToList();
        concatenated.Should().HaveCount(6);
    }
}
