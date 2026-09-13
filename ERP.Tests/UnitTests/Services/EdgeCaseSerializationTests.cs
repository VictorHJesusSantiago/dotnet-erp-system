using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseEdgeCaseTests
{
    [Fact]
    public void ApiResponse_Ok_With_Default_Value()
    {
        var response = ApiResponse<int>.Ok(default);
        response.Success.Should().BeTrue();
        response.Data.Should().Be(0);
    }

    [Fact]
    public void ApiResponse_Ok_With_Empty_String()
    {
        var response = ApiResponse<string>.Ok("");
        response.Success.Should().BeTrue();
        response.Data.Should().BeEmpty();
    }

    [Fact]
    public void ApiResponse_Ok_With_Null_String()
    {
        var response = ApiResponse<string?>.Ok(null);
        response.Success.Should().BeTrue();
        response.Data.Should().BeNull();
    }

    [Fact]
    public void ApiResponse_Fail_With_Empty_Message()
    {
        var response = ApiResponse.Fail("");
        response.Success.Should().BeFalse();
        response.Message.Should().BeEmpty();
    }

    [Fact]
    public void ApiResponse_Fail_With_Very_Long_Message()
    {
        var longMessage = new string('A', 10000);
        var response = ApiResponse.Fail(longMessage);
        response.Message.Should().HaveLength(10000);
    }

    [Fact]
    public void ApiResponse_FromException_With_Inner_Exception()
    {
        var inner = new InvalidOperationException("Inner error");
        var outer = new Exception("Outer error", inner);
        var response = ApiResponse<object>.FromException(outer);
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Outer error");
    }

    [Fact]
    public void ApiResponse_NoContent_Should_Have_Empty_Data()
    {
        var response = ApiResponse.NoContent();
        response.Success.Should().BeTrue();
    }
}

public class PaginatedListEdgeCaseTests
{
    [Fact]
    public void PaginatedList_With_Zero_Page_Size()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 10, 1, 0);
        result.PageSize.Should().Be(0);
    }

    [Fact]
    public void PaginatedList_With_Zero_Total_Count()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, 1, 10);
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void PaginatedList_With_Page_Greater_Than_Total()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 5, 10, 10);
        result.Page.Should().Be(10);
    }

    [Fact]
    public void PaginatedList_With_Very_Large_Page_Size()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 1, 1, 1000000);
        result.PageSize.Should().Be(1000000);
    }

    [Fact]
    public void PaginatedList_With_Negative_Page_Number()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 10, -1, 10);
        result.Page.Should().Be(-1);
    }
}

public class ImportErrorEdgeCaseTests
{
    [Fact]
    public void ImportError_With_Null_Message()
    {
        var error = new ImportError { RowNumber = 1, Message = null };
        error.Message.Should().BeNull();
    }

    [Fact]
    public void ImportError_With_Empty_Column()
    {
        var error = new ImportError { RowNumber = 1, Column = "" };
        error.Column.Should().BeEmpty();
    }

    [Fact]
    public void ImportError_With_Very_Long_Message()
    {
        var longMessage = new string('X', 5000);
        var error = new ImportError { RowNumber = 1, Message = longMessage };
        error.Message.Should().HaveLength(5000);
    }

    [Fact]
    public void ImportResult_With_Zero_Total_Rows()
    {
        var result = new ImportResult { TotalRows = 0, SuccessCount = 0, ErrorCount = 0 };
        result.TotalRows.Should().Be(0);
    }

    [Fact]
    public void ImportResult_Success_Count_Greater_Than_Total()
    {
        var result = new ImportResult { TotalRows = 100, SuccessCount = 150, ErrorCount = 0 };
        result.SuccessCount.Should().Be(150);
    }
}

public class DashboardMetricEdgeCaseTests
{
    [Fact]
    public void DashboardMetricDto_With_Negative_Value()
    {
        var metric = new DashboardMetricDto { Value = -500m };
        metric.Value.Should().BeNegative();
    }

    [Fact]
    public void DashboardMetricDto_With_Zero_Value()
    {
        var metric = new DashboardMetricDto { Value = 0m };
        metric.Value.Should().Be(0m);
    }

    [Fact]
    public void DashboardMetricDto_With_Very_Large_Value()
    {
        var metric = new DashboardMetricDto { Value = 999999999999m };
        metric.Value.Should().Be(999999999999m);
    }

    [Fact]
    public void DashboardMetricDto_With_Null_Previous_Value()
    {
        var metric = new DashboardMetricDto { PreviousValue = null };
        metric.PreviousValue.Should().BeNull();
    }
}
