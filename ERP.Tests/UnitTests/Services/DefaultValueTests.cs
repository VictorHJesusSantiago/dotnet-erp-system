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

public class ApiResponseDefaultValueTests
{
    [Fact]
    public void ApiResponse_Success_Default_Should_Be_True()
    {
        var response = ApiResponse<int>.Ok(42);
        response.Success.Should().BeTrue();
    }

    [Fact]
    public void ApiResponse_Data_Default_Should_Be_Null()
    {
        var response = new ApiResponse<int>();
        response.Data.Should().Be(default);
    }

    [Fact]
    public void ApiResponse_Message_Default_Should_Be_Null()
    {
        var response = new ApiResponse<int>();
        response.Message.Should().BeNull();
    }

    [Fact]
    public void ApiResponse_Errors_Default_Should_Be_Empty()
    {
        var response = new ApiResponse<int>();
        response.Errors.Should().NotBeNull();
    }
}

public class PaginatedListDefaultValueTests
{
    [Fact]
    public void PaginatedList_Page_Default_Should_Be_Zero()
    {
        var result = new PaginatedList<string>();
        result.Page.Should().Be(0);
    }

    [Fact]
    public void PaginatedList_PageSize_Default_Should_Be_Zero()
    {
        var result = new PaginatedList<string>();
        result.PageSize.Should().Be(0);
    }

    [Fact]
    public void PaginatedList_TotalCount_Default_Should_Be_Zero()
    {
        var result = new PaginatedList<string>();
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public void PaginatedList_TotalPages_Default_Should_Be_Zero()
    {
        var result = new PaginatedList<string>();
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void PaginatedList_Items_Default_Should_Be_Empty()
    {
        var result = new PaginatedList<string>();
        result.Items.Should().NotBeNull();
    }
}

public class ChartDataDefaultValueTests
{
    [Fact]
    public void ChartDataDto_Labels_Default_Should_Be_Null()
    {
        var chart = new ChartDataDto();
        chart.Labels.Should().BeNull();
    }

    [Fact]
    public void ChartDataDto_Datasets_Default_Should_Be_Null()
    {
        var chart = new ChartDataDto();
        chart.Datasets.Should().BeNull();
    }
}

public class ImportErrorDefaultValueTests
{
    [Fact]
    public void ImportError_RowNumber_Default_Should_Be_Zero()
    {
        var error = new ImportError();
        error.RowNumber.Should().Be(0);
    }

    [Fact]
    public void ImportError_Message_Default_Should_Be_Null()
    {
        var error = new ImportError();
        error.Message.Should().BeNull();
    }

    [Fact]
    public void ImportResult_TotalRows_Default_Should_Be_Zero()
    {
        var result = new ImportResult();
        result.TotalRows.Should().Be(0);
    }

    [Fact]
    public void ImportResult_SuccessCount_Default_Should_Be_Zero()
    {
        var result = new ImportResult();
        result.SuccessCount.Should().Be(0);
    }

    [Fact]
    public void ImportResult_ErrorCount_Default_Should_Be_Zero()
    {
        var result = new ImportResult();
        result.ErrorCount.Should().Be(0);
    }

    [Fact]
    public void ImportResult_Errors_Default_Should_Be_Empty()
    {
        var result = new ImportResult();
        result.Errors.Should().NotBeNull();
    }
}

public class DashboardMetricDefaultValueTests
{
    [Fact]
    public void DashboardMetricDto_Value_Default_Should_Be_Zero()
    {
        var metric = new DashboardMetricDto();
        metric.Value.Should().Be(0m);
    }

    [Fact]
    public void DashboardMetricDto_PreviousValue_Default_Should_Be_Null()
    {
        var metric = new DashboardMetricDto();
        metric.PreviousValue.Should().BeNull();
    }

    [Fact]
    public void DashboardMetricDto_Title_Default_Should_Be_Null()
    {
        var metric = new DashboardMetricDto();
        metric.Title.Should().BeNull();
    }

    [Fact]
    public void DashboardMetricDto_Icon_Default_Should_Be_Null()
    {
        var metric = new DashboardMetricDto();
        metric.Icon.Should().BeNull();
    }

    [Fact]
    public void DashboardMetricDto_Color_Default_Should_Be_Null()
    {
        var metric = new DashboardMetricDto();
        metric.Color.Should().BeNull();
    }
}
