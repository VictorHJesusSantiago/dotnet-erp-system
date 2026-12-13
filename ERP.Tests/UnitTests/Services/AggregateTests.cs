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

public class ApiResponseAdvancedAggregateTestsFromAggregateTests
{
    [Fact]
    public void Aggregate_ApiResponses()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var result = responses.Aggregate((r1, r2) => ApiResponse<int>.Ok(r1.Data + r2.Data));
        result.Data.Should().Be(15);
    }

    [Fact]
    public void Aggregate_ApiResponses_With_Seed()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var result = responses.Aggregate(0, (acc, r) => acc + r.Data);
        result.Should().Be(15);
    }
}

public class PaginatedListAdvancedAggregateTestsFromAggregateTests
{
    [Fact]
    public void Aggregate_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var total = result.Items.Aggregate(0m, (acc, p) => acc + p.UnitPrice);
        total.Should().Be(550m);
    }
}

public class ChartDataAdvancedAggregateTests
{
    [Fact]
    public void Aggregate_ChartData_Data()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var total = chart.Datasets[0].Data.Aggregate(0m, (acc, d) => acc + d);
        total.Should().Be(485000m);
    }
}

public class ImportErrorAdvancedAggregateTestsFromAggregateTests
{
    [Fact]
    public void Aggregate_ImportErrors()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var result = errors.Aggregate("", (acc, e) => acc + e.RowNumber + ",");
        result.Should().Be("1,2,3,4,5,");
    }
}

public class DashboardMetricAdvancedAggregateTestsFromAggregateTests
{
    [Fact]
    public void Aggregate_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var total = metrics.Aggregate(0m, (acc, m) => acc + m.Value);
        total.Should().Be(15000m);
    }
}
