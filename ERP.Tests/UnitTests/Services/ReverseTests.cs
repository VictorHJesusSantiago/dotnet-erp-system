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

public class ApiResponseAdvancedReverseTestsFromReverseTests
{
    [Fact]
    public void Reverse_ApiResponses()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var reversed = responses.Reverse().ToList();
        reversed[0].Data.Should().Be(5);
        reversed[4].Data.Should().Be(1);
    }
}

public class PaginatedListAdvancedReverseTestsFromReverseTests
{
    [Fact]
    public void Reverse_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var reversed = result.Items.Reverse().ToList();
        reversed[0].SKU.Should().Be("SKU010");
        reversed[9].SKU.Should().Be("SKU001");
    }
}

public class ChartDataAdvancedReverseTests
{
    [Fact]
    public void Reverse_ChartData_Labels()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var reversed = chart.Labels.Reverse().ToList();
        reversed[0].Should().Be("Q4");
        reversed[3].Should().Be("Q1");
    }
}

public class ImportErrorAdvancedReverseTestsFromReverseTests
{
    [Fact]
    public void Reverse_ImportErrors()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var reversed = errors.Reverse().ToList();
        reversed[0].RowNumber.Should().Be(5);
        reversed[4].RowNumber.Should().Be(1);
    }
}

public class DashboardMetricAdvancedReverseTestsFromReverseTests
{
    [Fact]
    public void Reverse_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var reversed = metrics.Reverse().ToList();
        reversed[0].Title.Should().Be("Metric5");
        reversed[4].Title.Should().Be("Metric1");
    }
}
