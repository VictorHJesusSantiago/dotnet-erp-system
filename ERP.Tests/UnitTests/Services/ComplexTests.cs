using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.CRM;
using ERP.Application.DTOs.Manufacturing;
using ERP.Application.DTOs.SupplyChain;
using ERP.Application.DTOs.DocumentManagement;
using ERP.Application.DTOs.Reporting;
using ERP.Application.DTOs.UserManagement;
using ERP.Application.DTOs.Settings;
using ERP.Application.DTOs.Email;
using ERP.Application.DTOs.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseComplexTests
{
    [Fact]
    public void ApiResponse_Should_Handle_Very_Large_Data()
    {
        var largeData = Enumerable.Range(1, 10000).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D5}",
            FirstName = $"First{i}",
            LastName = $"Last{i}",
            Email = $"user{i}@test.com"
        }).ToList();
        var response = ApiResponse<List<EmployeeListDto>>.Ok(largeData);
        response.Data.Should().HaveCount(10000);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Deep_Nesting()
    {
        var nested = new Dictionary<string, List<Dictionary<string, int>>>
        {
            ["group1"] = new List<Dictionary<string, int>>
            {
                new() { ["key1"] = 1, ["key2"] = 2 },
                new() { ["key3"] = 3, ["key4"] = 4 }
            }
        };
        var response = ApiResponse<Dictionary<string, List<Dictionary<string, int>>>>.Ok(nested);
        response.Data["group1"].Should().HaveCount(2);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Complex_Collections()
    {
        var complex = new List<Tuple<string, int, decimal>>
        {
            Tuple.Create("Item1", 10, 100.50m),
            Tuple.Create("Item2", 20, 200.75m),
            Tuple.Create("Item3", 30, 300.25m)
        };
        var response = ApiResponse<List<Tuple<string, int, decimal>>>.Ok(complex);
        response.Data.Should().HaveCount(3);
    }
}

public class PaginatedListComplexTests
{
    [Fact]
    public void PaginatedList_Should_Handle_Various_Page_Sizes()
    {
        var items = Enumerable.Range(1, 100).Select(i => $"Item{i}").ToList();
        var sizes = new[] { 1, 5, 10, 20, 25, 50, 100 };
        foreach (var size in sizes)
        {
            var result = PaginatedList<string>.Create(items, 100, 1, size);
            result.PageSize.Should().Be(size);
        }
    }

    [Fact]
    public void PaginatedList_Should_Handle_Various_Page_Numbers()
    {
        var items = Enumerable.Range(1, 100).Select(i => $"Item{i}").ToList();
        var result = PaginatedList<string>.Create(items, 100, 5, 10);
        result.Page.Should().Be(5);
        result.HasPreviousPage.Should().BeTrue();
        result.HasNextPage.Should().BeTrue();
    }
}

public class ChartDataComplexTests
{
    [Fact]
    public void ChartData_Should_Handle_Many_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = Enumerable.Range(1, 20).Select(i => $"Label{i}").ToList(),
            Datasets = Enumerable.Range(1, 15).Select(ds => new ChartDatasetDto
            {
                Label = $"Dataset{ds}",
                Data = Enumerable.Range(1, 20).Select(d => (decimal)(d * ds)).ToList()
            }).ToList()
        };
        chart.Datasets.Should().HaveCount(15);
        chart.Labels.Should().HaveCount(20);
    }

    [Fact]
    public void ChartData_Should_Handle_Single_Dataset()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        chart.Datasets.Should().HaveCount(1);
    }
}

public class ImportResultComplexTests
{
    [Fact]
    public void ImportResult_Should_Handle_Many_Errors()
    {
        var result = new ImportResult
        {
            TotalRows = 1000,
            SuccessCount = 800,
            ErrorCount = 200,
            Errors = Enumerable.Range(1, 200).Select(i => new ImportError
            {
                RowNumber = i,
                Message = $"Error at row {i}: Invalid data",
                Column = $"Column{i % 5}",
                Value = $"InvalidValue{i}"
            }).ToList()
        };
        result.Errors.Should().HaveCount(200);
    }

    [Fact]
    public void ImportResult_Should_Handle_Complex_Error_Messages()
    {
        var error = new ImportError
        {
            RowNumber = 42,
            Message = "Multiple validation errors: 'Email' is required, 'Phone' must be in format '+XX-XXX-XXX-XXXX', 'Amount' must be greater than 0",
            Column = "Email,Phone,Amount",
            Value = "invalid-data"
        };
        error.Message.Should().Contain("Email");
        error.Message.Should().Contain("Phone");
        error.Message.Should().Contain("Amount");
    }
}

public class DashboardMetricComplexTests
{
    [Fact]
    public void DashboardMetricDto_Should_Calculate_Cumulative_Change()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m, PreviousValue = 80000m },
            new() { Title = "Expenses", Value = 60000m, PreviousValue = 55000m },
            new() { Title = "Profit", Value = 40000m, PreviousValue = 25000m }
        };
        var totalCurrent = metrics.Sum(m => m.Value);
        var totalPrevious = metrics.Sum(m => m.PreviousValue ?? 0m);
        totalCurrent.Should().Be(200000m);
        totalPrevious.Should().Be(160000m);
    }

    [Fact]
    public void DashboardMetricDto_Should_Handle_Mixed_Null_Values()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m, PreviousValue = 80000m },
            new() { Title = "New Metric", Value = 50000m, PreviousValue = null }
        };
        metrics[0].PreviousValue.Should().Be(80000m);
        metrics[1].PreviousValue.Should().BeNull();
    }
}
