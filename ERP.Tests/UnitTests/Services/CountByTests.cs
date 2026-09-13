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

public class ApiResponseAdvancedCountByTests
{
    [Fact]
    public void CountBy_ApiResponses()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var countBy = responses.CountBy(r => r.Data > 5);
        countBy[true].Should().Be(5);
        countBy[false].Should().Be(5);
    }
}

public class PaginatedListAdvancedCountByTests
{
    [Fact]
    public void CountBy_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 20).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m,
            Category = i % 2 == 0 ? "Electronics" : "Clothing"
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        var countBy = result.Items.CountBy(p => p.Category);
        countBy["Electronics"].Should().Be(10);
        countBy["Clothing"].Should().Be(10);
    }
}

public class ChartDataAdvancedCountByTests
{
    [Fact]
    public void CountBy_ChartData_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } },
                new() { Label = "Expenses", Data = new List<decimal> { 80000, 90000, 85000, 100000 } }
            }
        };
        var countBy = chart.Datasets.CountBy(d => d.Data.Sum() > 200000);
        countBy[true].Should().Be(1);
        countBy[false].Should().Be(1);
    }
}

public class ImportErrorAdvancedCountByTests
{
    [Fact]
    public void CountBy_ImportErrors()
    {
        var errors = Enumerable.Range(1, 12).Select(i => new ImportError
        {
            RowNumber = i,
            Column = i % 3 == 0 ? "Email" : i % 3 == 1 ? "Phone" : "Amount",
            Message = $"Error {i}"
        }).ToList();
        var countBy = errors.CountBy(e => e.Column);
        countBy["Email"].Should().Be(4);
        countBy["Phone"].Should().Be(4);
        countBy["Amount"].Should().Be(4);
    }
}

public class DashboardMetricAdvancedCountByTests
{
    [Fact]
    public void CountBy_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 9).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}",
            Value = i * 1000m,
            Color = i % 3 == 0 ? "green" : i % 3 == 1 ? "red" : "blue"
        }).ToList();
        var countBy = metrics.CountBy(m => m.Color);
        countBy["green"].Should().Be(3);
        countBy["red"].Should().Be(3);
        countBy["blue"].Should().Be(3);
    }
}
