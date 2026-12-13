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

public class ApiResponseAdvancedSelectManyTestsFromSelectManyTests
{
    [Fact]
    public void SelectMany_ApiResponses()
    {
        var responses = new List<ApiResponse<List<int>>>
        {
            ApiResponse<List<int>>.Ok(new List<int> { 1, 2, 3 }),
            ApiResponse<List<int>>.Ok(new List<int> { 4, 5, 6 })
        };
        var flattened = responses.SelectMany(r => r.Data).ToList();
        flattened.Should().HaveCount(6);
        flattened[0].Should().Be(1);
        flattened[5].Should().Be(6);
    }
}

public class PaginatedListAdvancedSelectManyTestsFromSelectManyTests
{
    [Fact]
    public void SelectMany_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m,
            Tags = new List<string> { $"Tag{i}", $"Category{i % 2}" }
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var allTags = result.Items.SelectMany(p => p.Tags).ToList();
        allTags.Should().HaveCount(10);
    }
}

public class ChartDataAdvancedSelectManyTests
{
    [Fact]
    public void SelectMany_ChartData_Datasets()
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
        var allData = chart.Datasets.SelectMany(d => d.Data).ToList();
        allData.Should().HaveCount(8);
    }
}

public class ImportErrorAdvancedSelectManyTestsFromSelectManyTests
{
    [Fact]
    public void SelectMany_ImportErrors()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError
        {
            RowNumber = i,
            Message = $"Error {i}",
            Column = $"Col1,Col2,Col3"
        }).ToList();
        var allColumns = errors.SelectMany(e => e.Column.Split(',')).ToList();
        allColumns.Should().HaveCount(15);
    }
}

public class DashboardMetricAdvancedSelectManyTestsFromSelectManyTests
{
    [Fact]
    public void SelectMany_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}",
            Value = i * 1000m,
            RelatedMetrics = new List<string> { $"Related{i}_1", $"Related{i}_2" }
        }).ToList();
        var allRelated = metrics.SelectMany(m => m.RelatedMetrics).ToList();
        allRelated.Should().HaveCount(6);
    }
}
