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

public class ApiResponseAdvancedContainsTestsFromContainsTests
{
    [Fact]
    public void Contains_ApiResponses()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var target = ApiResponse<int>.Ok(3);
        responses.Contains(target).Should().BeTrue();
    }
}

public class PaginatedListAdvancedContainsTestsFromContainsTests
{
    [Fact]
    public void Contains_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.Any(p => p.SKU == "SKU005").Should().BeTrue();
    }
}

public class ChartDataAdvancedContainsTests
{
    [Fact]
    public void Contains_ChartData_Labels()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        chart.Labels.Contains("Q3").Should().BeTrue();
        chart.Labels.Contains("Q5").Should().BeFalse();
    }
}

public class ImportErrorAdvancedContainsTestsFromContainsTests
{
    [Fact]
    public void Contains_ImportErrors()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        errors.Any(e => e.RowNumber == 3).Should().BeTrue();
        errors.Any(e => e.RowNumber == 10).Should().BeFalse();
    }
}

public class DashboardMetricAdvancedContainsTestsFromContainsTests
{
    [Fact]
    public void Contains_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        metrics.Any(m => m.Title == "Revenue").Should().BeTrue();
        metrics.Any(m => m.Title == "Tax").Should().BeFalse();
    }
}
