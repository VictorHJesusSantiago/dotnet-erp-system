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

public class ApiResponseAdvancedSequenceEqualTestsFromSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_ApiResponses()
    {
        var responses1 = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var responses2 = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses1.SequenceEqual(responses2).Should().BeTrue();
    }

    [Fact]
    public void SequenceEqual_Different_ApiResponses()
    {
        var responses1 = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var responses2 = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i + 10)).ToList();
        responses1.SequenceEqual(responses2).Should().BeFalse();
    }
}

public class PaginatedListAdvancedSequenceEqualTestsFromSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_PaginatedList_Items()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        result1.Items.Select(p => p.SKU).SequenceEqual(result2.Items.Select(p => p.SKU)).Should().BeTrue();
    }
}

public class ChartDataAdvancedSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_ChartData_Labels()
    {
        var chart1 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var chart2 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        chart1.Labels.SequenceEqual(chart2.Labels).Should().BeTrue();
    }
}

public class ImportErrorAdvancedSequenceEqualTestsFromSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_ImportErrors()
    {
        var errors1 = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var errors2 = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        errors1.Select(e => e.RowNumber).SequenceEqual(errors2.Select(e => e.RowNumber)).Should().BeTrue();
    }
}

public class DashboardMetricAdvancedSequenceEqualTestsFromSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_DashboardMetrics()
    {
        var metrics1 = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m }
        };
        var metrics2 = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m }
        };
        metrics1.Select(m => m.Title).SequenceEqual(metrics2.Select(m => m.Title)).Should().BeTrue();
    }
}
