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

public class ApiResponseAdvancedZipTestsFromZipTests
{
    [Fact]
    public void Zip_ApiResponses()
    {
        var responses1 = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var responses2 = Enumerable.Range(1, 5).Select(i => ApiResponse<string>.Ok($"Item{i}")).ToList();
        var zipped = responses1.Zip(responses2, (r1, r2) => new { r1.Data, r2.Data }).ToList();
        zipped.Should().HaveCount(5);
        zipped[0].Data.Should().Be(1);
        zipped[0].Data.Should().Be("Item1");
    }
}

public class PaginatedListAdvancedZipTestsFromZipTests
{
    [Fact]
    public void Zip_PaginatedList_Items()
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
            SKU = $"ALT{i:D3}",
            Name = $"Alt Product {i}",
            UnitPrice = i * 20m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        var zipped = result1.Items.Zip(result2.Items, (p1, p2) => new { p1.SKU, p2.SKU }).ToList();
        zipped.Should().HaveCount(5);
    }
}

public class ChartDataAdvancedZipTests
{
    [Fact]
    public void Zip_ChartData_Labels_With_Data()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var zipped = chart.Labels.Zip(chart.Datasets[0].Data, (label, value) => new { Label = label, Value = value }).ToList();
        zipped.Should().HaveCount(4);
        zipped[0].Label.Should().Be("Q1");
        zipped[0].Value.Should().Be(100000m);
    }
}

public class ImportErrorAdvancedZipTestsFromZipTests
{
    [Fact]
    public void Zip_ImportErrors()
    {
        var errors1 = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var errors2 = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Column = $"Column{i}" }).ToList();
        var zipped = errors1.Zip(errors2, (e1, e2) => new { e1.RowNumber, e2.Column }).ToList();
        zipped.Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedZipTestsFromZipTests
{
    [Fact]
    public void Zip_DashboardMetrics()
    {
        var metrics1 = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var metrics2 = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto { Title = $"Target{i}", Value = i * 1500m }).ToList();
        var zipped = metrics1.Zip(metrics2, (m1, m2) => new { Actual = m1.Value, Target = m2.Value }).ToList();
        zipped.Should().HaveCount(3);
        zipped[0].Actual.Should().Be(1000m);
        zipped[0].Target.Should().Be(1500m);
    }
}
