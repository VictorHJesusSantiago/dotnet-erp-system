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

public class ApiResponseAdvancedAverageByTests
{
    [Fact]
    public void AverageBy_ApiResponses()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i * 10)).ToList();
        var avgBy = responses.Average(r => r.Data);
        avgBy.Should().Be(30);
    }
}

public class PaginatedListAdvancedAverageByTests
{
    [Fact]
    public void AverageBy_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var avgBy = result.Items.Average(p => p.UnitPrice);
        avgBy.Should().Be(55m);
    }
}

public class ChartDataAdvancedAverageByTests
{
    [Fact]
    public void AverageBy_ChartData_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var avgBy = chart.Datasets.Average(d => d.Data.Average());
        avgBy.Should().Be(121250m);
    }
}

public class ImportErrorAdvancedAverageByTests
{
    [Fact]
    public void AverageBy_ImportErrors()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var avgBy = errors.Average(e => e.RowNumber);
        avgBy.Should().Be(30);
    }
}

public class DashboardMetricAdvancedAverageByTests
{
    [Fact]
    public void AverageBy_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var avgBy = metrics.Average(m => m.Value);
        avgBy.Should().Be(3000m);
    }
}
