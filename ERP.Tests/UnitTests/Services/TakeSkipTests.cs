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

public class ApiResponseAdvancedTakeTestsFromTakeSkipTests
{
    [Fact]
    public void Take_ApiResponses()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var taken = responses.Take(3).ToList();
        taken.Should().HaveCount(3);
        taken[0].Data.Should().Be(1);
        taken[2].Data.Should().Be(3);
    }

    [Fact]
    public void TakeLast_ApiResponses()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var taken = responses.TakeLast(3).ToList();
        taken.Should().HaveCount(3);
        taken[0].Data.Should().Be(8);
        taken[2].Data.Should().Be(10);
    }

    [Fact]
    public void Skip_ApiResponses()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var skipped = responses.Skip(7).ToList();
        skipped.Should().HaveCount(3);
        skipped[0].Data.Should().Be(8);
    }
}

public class PaginatedListAdvancedTakeTestsFromTakeSkipTests
{
    [Fact]
    public void Take_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 20).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        var taken = result.Items.Take(5).ToList();
        taken.Should().HaveCount(5);
        taken[0].SKU.Should().Be("SKU001");
    }

    [Fact]
    public void Skip_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 20).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        var skipped = result.Items.Skip(15).ToList();
        skipped.Should().HaveCount(5);
        skipped[0].SKU.Should().Be("SKU016");
    }
}

public class ChartDataAdvancedTakeTests
{
    [Fact]
    public void Take_ChartData_Labels()
    {
        var chart = new ChartDataDto
        {
            Labels = Enumerable.Range(1, 12).Select(i => $"Month{i}").ToList(),
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = Enumerable.Range(1, 12).Select(i => (decimal)(i * 10000)).ToList() }
            }
        };
        var taken = chart.Labels.Take(3).ToList();
        taken.Should().HaveCount(3);
        taken[0].Should().Be("Month1");
    }
}

public class ImportErrorAdvancedTakeTestsFromTakeSkipTests
{
    [Fact]
    public void Take_ImportErrors()
    {
        var errors = Enumerable.Range(1, 20).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var taken = errors.Take(5).ToList();
        taken.Should().HaveCount(5);
        taken[0].RowNumber.Should().Be(1);
    }
}

public class DashboardMetricAdvancedTakeTestsFromTakeSkipTests
{
    [Fact]
    public void Take_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var taken = metrics.Take(3).ToList();
        taken.Should().HaveCount(3);
        taken[0].Title.Should().Be("Metric1");
    }
}
