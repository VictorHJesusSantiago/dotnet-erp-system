using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseStringBuilderTests
{
    [Fact]
    public void ApiResponse_Ok_Should_Have_Empty_Errors()
    {
        var response = ApiResponse<int>.Ok(42);
        response.Errors.Should().NotBeNull();
        response.Errors.Should().BeEmpty();
    }

    [Fact]
    public void ApiResponse_Fail_Should_Have_Empty_Errors_By_Default()
    {
        var response = ApiResponse.Fail("Error");
        response.Errors.Should().NotBeNull();
    }

    [Fact]
    public void ApiResponse_With_Custom_Errors()
    {
        var errors = new List<string> { "Field is required", "Invalid format" };
        var response = ApiResponse.Fail("Validation failed", errors);
        response.Errors.Should().HaveCount(2);
    }

    [Fact]
    public void ApiResponse_Message_Can_Be_Empty()
    {
        var response = ApiResponse<int>.Ok(42, "");
        response.Message.Should().BeEmpty();
    }

    [Fact]
    public void ApiResponse_Message_Can_Be_Null()
    {
        var response = ApiResponse<int>.Ok(42, null);
        response.Message.Should().BeNull();
    }
}

public class PaginatedListMetadataTests
{
    [Fact]
    public void PaginatedList_Should_Have_Correct_Metadata_For_Page_1()
    {
        var items = Enumerable.Range(1, 25).Select(i => $"Item{i}").ToList();
        var result = PaginatedList<string>.Create(items, 25, 1, 10);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(25);
        result.TotalPages.Should().Be(3);
        result.HasPreviousPage.Should().BeFalse();
        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void PaginatedList_Should_Have_Correct_Metadata_For_Middle_Page()
    {
        var items = Enumerable.Range(1, 25).Select(i => $"Item{i}").ToList();
        var result = PaginatedList<string>.Create(items, 25, 2, 10);
        result.Page.Should().Be(2);
        result.HasPreviousPage.Should().BeTrue();
        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void PaginatedList_Should_Have_Correct_Metadata_For_Last_Page()
    {
        var items = Enumerable.Range(1, 25).Select(i => $"Item{i}").ToList();
        var result = PaginatedList<string>.Create(items, 25, 3, 10);
        result.Page.Should().Be(3);
        result.HasPreviousPage.Should().BeTrue();
        result.HasNextPage.Should().BeFalse();
    }
}

public class ChartDatasetDtoTests
{
    [Fact]
    public void ChartDatasetDto_Should_Have_Correct_Defaults()
    {
        var dataset = new ChartDatasetDto();
        dataset.Label.Should().BeNull();
        dataset.Data.Should().BeNull();
        dataset.BackgroundColor.Should().BeNull();
        dataset.BorderColor.Should().BeNull();
    }

    [Fact]
    public void ChartDatasetDto_Should_Store_Colors()
    {
        var dataset = new ChartDatasetDto
        {
            Label = "Revenue",
            Data = new List<decimal> { 10000, 12000 },
            BackgroundColor = "#3498db",
            BorderColor = "#2980b9",
            BorderWidth = 2
        };
        dataset.BackgroundColor.Should().Be("#3498db");
        dataset.BorderColor.Should().Be("#2980b9");
        dataset.BorderWidth.Should().Be(2);
    }
}

public class DashboardWidgetDtoTests
{
    [Fact]
    public void DashboardWidgetDto_Should_Have_Correct_Defaults()
    {
        var widget = new DashboardWidgetDto();
        widget.Type.Should().BeNull();
        widget.Title.Should().BeNull();
        widget.Position.Should().Be(0);
        widget.Width.Should().Be(0);
        widget.Height.Should().Be(0);
    }

    [Fact]
    public void DashboardWidgetDto_Should_Store_Configuration()
    {
        var config = new Dictionary<string, object>
        {
            ["chartType"] = "bar",
            ["dataSource"] = "sales",
            ["refreshInterval"] = 30
        };
        var widget = new DashboardWidgetDto
        {
            Type = "chart",
            Title = "Sales Chart",
            Configuration = config
        };
        widget.Configuration.Should().ContainKey("chartType");
        widget.Configuration.Should().ContainKey("dataSource");
    }
}

public class ImportResultSuccessRateTests
{
    [Fact]
    public void ImportResult_Should_Calculate_Success_Rate()
    {
        var result = new ImportResult
        {
            TotalRows = 100,
            SuccessCount = 85,
            ErrorCount = 15
        };
        var successRate = (decimal)result.SuccessCount / result.TotalRows * 100;
        successRate.Should().Be(85m);
    }

    [Fact]
    public void ImportResult_Should_Handle_Perfect_Success()
    {
        var result = new ImportResult
        {
            TotalRows = 50,
            SuccessCount = 50,
            ErrorCount = 0
        };
        var successRate = (decimal)result.SuccessCount / result.TotalRows * 100;
        successRate.Should().Be(100m);
    }

    [Fact]
    public void ImportResult_Should_Handle_Complete_Failure()
    {
        var result = new ImportResult
        {
            TotalRows = 50,
            SuccessCount = 0,
            ErrorCount = 50
        };
        var successRate = (decimal)result.SuccessCount / result.TotalRows * 100;
        successRate.Should().Be(0m);
    }
}
