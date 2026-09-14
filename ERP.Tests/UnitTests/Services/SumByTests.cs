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

public class ApiResponseAdvancedSumByTests
{
    [Fact]
    public void SumBy_ApiResponses()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { EmployeeCode = $"EMP{i:D3}", HireDate = DateTime.UtcNow.AddYears(-i) })).ToList();
        var sumBy = responses.Sum(r => r.Data.HireDate.Year);
        sumBy.Should().BeGreaterThan(0);
    }
}

public class PaginatedListAdvancedSumByTests
{
    [Fact]
    public void SumBy_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var sumBy = result.Items.Sum(p => p.UnitPrice);
        sumBy.Should().Be(550m);
    }
}

public class ChartDataAdvancedSumByTests
{
    [Fact]
    public void SumBy_ChartData_Datasets()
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
        var sumBy = chart.Datasets.Sum(d => d.Data.Sum());
        sumBy.Should().Be(845000m);
    }
}

public class ImportErrorAdvancedSumByTests
{
    [Fact]
    public void SumBy_ImportErrors()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var sumBy = errors.Sum(e => e.RowNumber);
        sumBy.Should().Be(15);
    }
}

public class DashboardMetricAdvancedSumByTests
{
    [Fact]
    public void SumBy_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var sumBy = metrics.Sum(m => m.Value);
        sumBy.Should().Be(15000m);
    }
}
