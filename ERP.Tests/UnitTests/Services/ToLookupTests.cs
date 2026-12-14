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

public class ApiResponseAdvancedToLookupTestsFromToLookupTests
{
    [Fact]
    public void ToLookup_ApiResponses()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var lookup = responses.ToLookup(r => r.Data > 5);
        lookup[true].Should().HaveCount(5);
        lookup[false].Should().HaveCount(5);
    }
}

public class PaginatedListAdvancedToLookupTestsFromToLookupTests
{
    [Fact]
    public void ToLookup_PaginatedList_Items()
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
        var lookup = result.Items.ToLookup(p => p.Category);
        lookup["Electronics"].Should().HaveCount(10);
        lookup["Clothing"].Should().HaveCount(10);
    }
}

public class ChartDataAdvancedToLookupTests
{
    [Fact]
    public void ToLookup_ChartData_Datasets()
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
        var lookup = chart.Datasets.ToLookup(d => d.Data.Sum() > 100000);
        lookup[true].Should().HaveCount(1);
        lookup[false].Should().HaveCount(1);
    }
}

public class ImportErrorAdvancedToLookupTestsFromToLookupTests
{
    [Fact]
    public void ToLookup_ImportErrors()
    {
        var errors = Enumerable.Range(1, 10).Select(i => new ImportError
        {
            RowNumber = i,
            Column = i % 2 == 0 ? "Email" : "Phone",
            Message = $"Error {i}"
        }).ToList();
        var lookup = errors.ToLookup(e => e.Column);
        lookup["Email"].Should().HaveCount(5);
        lookup["Phone"].Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedToLookupTestsFromToLookupTests
{
    [Fact]
    public void ToLookup_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}",
            Value = i * 1000m,
            Color = i % 2 == 0 ? "green" : "red"
        }).ToList();
        var lookup = metrics.ToLookup(m => m.Color);
        lookup["green"].Should().HaveCount(5);
        lookup["red"].Should().HaveCount(5);
    }
}
