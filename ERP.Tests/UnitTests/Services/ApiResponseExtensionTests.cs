using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseExtensionTests
{
    [Fact]
    public void Ok_With_Message_Should_Set_Message()
    {
        var response = ApiResponse<int>.Ok(42, "Operation completed");
        response.Message.Should().Be("Operation completed");
        response.Data.Should().Be(42);
    }

    [Fact]
    public void Ok_Without_Message_Should_Have_Empty_Message()
    {
        var response = ApiResponse<int>.Ok(42);
        response.Message.Should().BeEmpty();
    }

    [Fact]
    public void Fail_With_Errors_Should_Set_Errors()
    {
        var errors = new List<string> { "Error 1", "Error 2" };
        var response = ApiResponse.Fail("Failed", errors);
        response.Errors.Should().HaveCount(2);
    }

    [Fact]
    public void FromException_Should_Create_Error_Response()
    {
        var ex = new InvalidOperationException("Something went wrong");
        var response = ApiResponse<int>.FromException(ex);
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Something went wrong");
    }

    [Fact]
    public void NoContent_Should_Create_Empty_Response()
    {
        var response = ApiResponse.NoContent();
        response.Success.Should().BeTrue();
    }

    [Fact]
    public void NotFound_Should_Create_NotFound_Response()
    {
        var response = ApiResponse<string>.NotFound("Not found");
        response.Success.Should().BeFalse();
    }
}

public class PaginatedListExtensionTests
{
    [Fact]
    public void Create_With_Various_PageNumbers_Should_Calculate_Correctly()
    {
        var items = Enumerable.Range(1, 25).Select(i => $"Item{i}").ToList();

        var page1 = PaginatedList<string>.Create(items, 25, 1, 10);
        page1.Items.Should().HaveCount(10);
        page1.TotalPages.Should().Be(3);

        var page2 = PaginatedList<string>.Create(items, 25, 2, 10);
        page2.Items.Should().HaveCount(10);

        var page3 = PaginatedList<string>.Create(items, 25, 3, 10);
        page3.Items.Should().HaveCount(5);
    }

    [Fact]
    public void Create_Should_Handle_Empty_Items()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, 1, 10);
        result.Items.Should().BeEmpty();
        result.TotalPages.Should().Be(0);
    }
}

public class DashboardMetricTests
{
    [Fact]
    public void DashboardMetricDto_Should_Store_Various_Types()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new DashboardMetricDto { Title = "Revenue", Value = 100000m, Icon = "dollar-sign" },
            new DashboardMetricDto { Title = "Customers", Value = 500m, Icon = "users" },
            new DashboardMetricDto { Title = "Orders", Value = 1250m, Icon = "shopping-cart" },
            new DashboardMetricDto { Title = "Growth", Value = 15.5m, Icon = "trending-up" }
        };

        metrics.Should().HaveCount(4);
        metrics[0].Title.Should().Be("Revenue");
    }
}

public class ImportErrorTests
{
    [Fact]
    public void ImportError_Should_Store_Row_Details()
    {
        var error = new ImportError
        {
            RowNumber = 5,
            Message = "Invalid email format",
            Column = "Email",
            Value = "not-an-email"
        };

        error.RowNumber.Should().Be(5);
        error.Column.Should().Be("Email");
    }

    [Fact]
    public void ImportResult_Should_Aggregate_Errors()
    {
        var result = new ImportResult
        {
            TotalRows = 100,
            SuccessCount = 95,
            ErrorCount = 5,
            Errors = new List<ImportError>
            {
                new ImportError { RowNumber = 10, Message = "Missing name" },
                new ImportError { RowNumber = 25, Message = "Invalid email" },
                new ImportError { RowNumber = 50, Message = "Duplicate code" },
                new ImportError { RowNumber = 75, Message = "Invalid amount" },
                new ImportError { RowNumber = 90, Message = "Missing phone" }
            }
        };

        result.Errors.Should().HaveCount(5);
        result.SuccessCount.Should().Be(95);
    }
}
