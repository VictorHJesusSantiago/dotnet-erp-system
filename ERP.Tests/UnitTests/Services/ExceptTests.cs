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

public class ApiResponseAdvancedExceptTestsFromExceptTests
{
    [Fact]
    public void Except_ApiResponses()
    {
        var responses1 = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var responses2 = Enumerable.Range(3, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var except = responses1.Except(responses2).ToList();
        except.Should().HaveCount(2);
        except[0].Data.Should().Be(1);
    }
}

public class PaginatedListAdvancedExceptTestsFromExceptTests
{
    [Fact]
    public void Except_PaginatedList_Items()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(3, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        var except = result1.Items.Except(result2.Items).ToList();
        except.Should().HaveCount(2);
    }
}

public class ChartDataAdvancedExceptTests
{
    [Fact]
    public void Except_ChartData_Labels()
    {
        var chart1 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000 } } }
        };
        var chart2 = new ChartDataDto
        {
            Labels = new List<string> { "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 120000, 115000, 150000 } } }
        };
        var except = chart1.Labels.Except(chart2.Labels).ToList();
        except.Should().HaveCount(1);
        except[0].Should().Be("Q1");
    }
}

public class ImportErrorAdvancedExceptTestsFromExceptTests
{
    [Fact]
    public void Except_ImportErrors()
    {
        var errors1 = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Column = $"Col{i}", Message = $"Error {i}" }).ToList();
        var errors2 = Enumerable.Range(3, 5).Select(i => new ImportError { RowNumber = i, Column = $"Col{i}", Message = $"Error {i}" }).ToList();
        var except = errors1.Except(errors2).ToList();
        except.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedExceptTestsFromExceptTests
{
    [Fact]
    public void Except_DashboardMetrics()
    {
        var metrics1 = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var metrics2 = Enumerable.Range(3, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var except = metrics1.Except(metrics2).ToList();
        except.Should().HaveCount(2);
    }
}
