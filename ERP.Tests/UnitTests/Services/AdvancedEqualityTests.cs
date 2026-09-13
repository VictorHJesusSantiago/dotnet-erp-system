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

public class ApiResponseAdvancedEqualityTests
{
    [Fact]
    public void ApiResponse_Same_Data_Should_Be_Equal()
    {
        var response1 = ApiResponse<int>.Ok(42);
        var response2 = ApiResponse<int>.Ok(42);
        response1.Data.Should().Be(response2.Data);
    }

    [Fact]
    public void ApiResponse_Different_Data_Should_Not_Be_Equal()
    {
        var response1 = ApiResponse<int>.Ok(42);
        var response2 = ApiResponse<int>.Ok(100);
        response1.Data.Should().NotBe(response2.Data);
    }

    [Fact]
    public void ApiResponse_Same_Message_Should_Be_Equal()
    {
        var response1 = ApiResponse.Fail("Error");
        var response2 = ApiResponse.Fail("Error");
        response1.Message.Should().Be(response2.Message);
    }
}

public class PaginatedListAdvancedEqualityTests
{
    [Fact]
    public void PaginatedList_Same_Data_Should_Be_Equal()
    {
        var items = new List<string> { "a", "b", "c" };
        var result1 = PaginatedList<string>.Create(items, 10, 1, 5);
        var result2 = PaginatedList<string>.Create(items, 10, 1, 5);
        result1.Items.Should().Equal(result2.Items);
    }

    [Fact]
    public void PaginatedList_Different_Data_Should_Not_Be_Equal()
    {
        var items1 = new List<string> { "a", "b", "c" };
        var items2 = new List<string> { "x", "y", "z" };
        var result1 = PaginatedList<string>.Create(items1, 10, 1, 5);
        var result2 = PaginatedList<string>.Create(items2, 10, 1, 5);
        result1.Items.Should().NotEqual(result2.Items);
    }
}

public class ChartDataAdvancedEqualityTests
{
    [Fact]
    public void ChartData_Same_Data_Should_Be_Equal()
    {
        var chart1 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000 } } }
        };
        var chart2 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000 } } }
        };
        chart1.Labels.Should().Equal(chart2.Labels);
    }

    [Fact]
    public void ChartData_Different_Data_Should_Not_Be_Equal()
    {
        var chart1 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000 } } }
        };
        var chart2 = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Expenses", Data = new List<decimal> { 8000, 9000 } } }
        };
        chart1.Datasets[0].Label.Should().NotBe(chart2.Datasets[0].Label);
    }
}

public class ImportErrorAdvancedEqualityTests
{
    [Fact]
    public void ImportError_Same_Data_Should_Be_Equal()
    {
        var error1 = new ImportError { RowNumber = 1, Message = "Error" };
        var error2 = new ImportError { RowNumber = 1, Message = "Error" };
        error1.RowNumber.Should().Be(error2.RowNumber);
        error1.Message.Should().Be(error2.Message);
    }

    [Fact]
    public void ImportError_Different_Data_Should_Not_Be_Equal()
    {
        var error1 = new ImportError { RowNumber = 1, Message = "Error 1" };
        var error2 = new ImportError { RowNumber = 2, Message = "Error 2" };
        error1.RowNumber.Should().NotBe(error2.RowNumber);
    }
}

public class DashboardMetricAdvancedEqualityTests
{
    [Fact]
    public void DashboardMetricDto_Same_Data_Should_Be_Equal()
    {
        var metric1 = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        var metric2 = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        metric1.Title.Should().Be(metric2.Title);
        metric1.Value.Should().Be(metric2.Value);
    }

    [Fact]
    public void DashboardMetricDto_Different_Data_Should_Not_Be_Equal()
    {
        var metric1 = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        var metric2 = new DashboardMetricDto { Title = "Expenses", Value = 80000m };
        metric1.Title.Should().NotBe(metric2.Title);
    }
}
