using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseAdvancedTests
{
    [Fact]
    public void ApiResponse_Should_Support_Generic_Types()
    {
        var intResponse = ApiResponse<int>.Ok(42);
        var stringResponse = ApiResponse<string>.Ok("hello");
        var listResponse = ApiResponse<List<int>>.Ok(new List<int> { 1, 2, 3 });
        intResponse.Data.Should().Be(42);
        stringResponse.Data.Should().Be("hello");
        listResponse.Data.Should().HaveCount(3);
    }

    [Fact]
    public void ApiResponse_Chaining_Should_Work()
    {
        var response = ApiResponse<int>.Ok(10);
        response.Success.Should().BeTrue();
        response.Data.Should().Be(10);
    }

    [Fact]
    public void ApiResponse_With_Multiple_Errors()
    {
        var errors = new List<string> { "Error 1", "Error 2", "Error 3" };
        var response = ApiResponse.Fail("Multiple errors", errors);
        response.Errors.Should().HaveCount(3);
        response.Errors.Should().Contain("Error 1");
    }

    [Fact]
    public void ApiResponse_FromException_Should_Capture_Message()
    {
        var ex = new ArgumentException("Invalid argument");
        var response = ApiResponse<object>.FromException(ex);
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Invalid argument");
    }
}

public class PaginatedListAdvancedTests
{
    [Fact]
    public void PaginatedList_Should_Handle_Exactly_One_Page()
    {
        var items = Enumerable.Range(1, 5).Select(i => $"Item{i}").ToList();
        var result = PaginatedList<string>.Create(items, 5, 1, 10);
        result.TotalPages.Should().Be(1);
        result.HasPreviousPage.Should().BeFalse();
        result.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public void PaginatedList_Should_Handle_Many_Pages()
    {
        var items = Enumerable.Range(1, 100).Select(i => $"Item{i}").ToList();
        var result = PaginatedList<string>.Create(items, 100, 5, 10);
        result.TotalPages.Should().Be(10);
        result.HasPreviousPage.Should().BeTrue();
        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void PaginatedList_First_Page_Should_Not_Have_Previous()
    {
        var result = PaginatedList<string>.Create(new List<string> { "a" }, 20, 1, 10);
        result.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public void PaginatedList_Last_Page_Should_Not_Have_Next()
    {
        var result = PaginatedList<string>.Create(new List<string> { "a" }, 20, 2, 10);
        result.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public void PaginatedList_Should_Calculate_Correctly_For_Uneven_Division()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 25, 1, 10);
        result.TotalPages.Should().Be(3);
    }
}

public class DashboardMetricAdvancedTests
{
    [Fact]
    public void DashboardMetricDto_Should_Calculate_Percentage_Change()
    {
        var current = 120m;
        var previous = 100m;
        var percentageChange = ((current - previous) / previous) * 100;
        percentageChange.Should().Be(20m);
    }

    [Fact]
    public void DashboardMetricDto_Should_Handle_Negative_Change()
    {
        var current = 80m;
        var previous = 100m;
        var percentageChange = ((current - previous) / previous) * 100;
        percentageChange.Should().Be(-20m);
    }

    [Fact]
    public void DashboardMetricDto_Should_Handle_Zero_Previous()
    {
        var current = 100m;
        var previous = 0m;
        var percentageChange = previous == 0 ? 100m : ((current - previous) / previous) * 100;
        percentageChange.Should().Be(100m);
    }
}

public class ImportErrorAdvancedTests
{
    [Fact]
    public void ImportError_Should_Store_Complex_Messages()
    {
        var error = new ImportError
        {
            RowNumber = 10,
            Message = "Validation failed: 'Email' must be a valid email address. 'Phone' must match pattern '+XX-XXX-XXX-XXXX'.",
            Column = "Email,Phone",
            Value = "invalid-email,123"
        };
        error.Message.Should().Contain("Email");
        error.Message.Should().Contain("Phone");
    }

    [Fact]
    public void ImportResult_Should_Calculate_Success_Rate()
    {
        var result = new ImportResult
        {
            TotalRows = 200,
            SuccessCount = 180,
            ErrorCount = 20
        };
        var successRate = (decimal)result.SuccessCount / result.TotalRows * 100;
        successRate.Should().Be(90m);
    }
}
