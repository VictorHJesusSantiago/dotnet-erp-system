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

public class ApiResponseAdvancedWhitespaceTests
{
    [Fact]
    public void ApiResponse_With_Whitespace_Message_Should_Be_Handled()
    {
        var response = ApiResponse.Fail("  Error  ");
        response.Message.Should().Contain("Error");
    }

    [Fact]
    public void ApiResponse_With_Empty_Message_Should_Be_Handled()
    {
        var response = ApiResponse.Fail("");
        response.Message.Should().BeEmpty();
    }

    [Fact]
    public void ApiResponse_With_Whitespace_Data_Should_Be_Handled()
    {
        var response = ApiResponse<string>.Ok("  hello  ");
        response.Data.Should().Contain("hello");
    }
}

public class PaginatedListAdvancedWhitespaceTests
{
    [Fact]
    public void PaginatedList_With_Whitespace_Items_Should_Be_Handled()
    {
        var items = new List<string> { "  a  ", "  b  ", "  c  " };
        var result = PaginatedList<string>.Create(items, 3, 1, 10);
        result.Items[0].Should().Contain("a");
    }

    [Fact]
    public void PaginatedList_With_Empty_Items_Should_Be_Handled()
    {
        var items = new List<string> { "", "", "" };
        var result = PaginatedList<string>.Create(items, 3, 1, 10);
        result.Items.Should().HaveCount(3);
    }
}

public class ChartDataAdvancedWhitespaceTests
{
    [Fact]
    public void ChartData_With_Whitespace_Labels_Should_Be_Handled()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "  Q1  ", "  Q2  " },
            Datasets = new List<ChartDatasetDto> { new() { Label = "  Revenue  ", Data = new List<decimal> { 10000, 12000 } } }
        };
        chart.Labels[0].Should().Contain("Q1");
        chart.Datasets[0].Label.Should().Contain("Revenue");
    }
}

public class ImportErrorAdvancedWhitespaceTests
{
    [Fact]
    public void ImportError_With_Whitespace_Message_Should_Be_Handled()
    {
        var error = new ImportError { RowNumber = 1, Message = "  Invalid data  " };
        error.Message.Should().Contain("Invalid data");
    }

    [Fact]
    public void ImportError_With_Empty_Message_Should_Be_Handled()
    {
        var error = new ImportError { RowNumber = 1, Message = "" };
        error.Message.Should().BeEmpty();
    }
}

public class DashboardMetricAdvancedWhitespaceTests
{
    [Fact]
    public void DashboardMetricDto_With_Whitespace_Title_Should_Be_Handled()
    {
        var metric = new DashboardMetricDto { Title = "  Revenue  " };
        metric.Title.Should().Contain("Revenue");
    }

    [Fact]
    public void DashboardMetricDto_With_Empty_Title_Should_Be_Handled()
    {
        var metric = new DashboardMetricDto { Title = "" };
        metric.Title.Should().BeEmpty();
    }
}
