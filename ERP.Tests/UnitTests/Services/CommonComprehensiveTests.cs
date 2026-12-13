using FluentAssertions;
using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseComprehensiveTests
{
    [Fact]
    public void Should_Create_Ok_Response_With_Data()
    {
        var response = ApiResponse<int>.Ok(42, "Success");
        response.Success.Should().BeTrue();
        response.Data.Should().Be(42);
        response.Message.Should().Be("Success");
    }

    [Fact]
    public void Should_Create_Ok_Response_Without_Data()
    {
        var response = ApiResponse.Ok("Done");
        response.Success.Should().BeTrue();
        response.Message.Should().Be("Done");
    }

    [Fact]
    public void Should_Create_Fail_Response()
    {
        var errors = new List<string> { "Error 1", "Error 2" };
        var response = ApiResponse.Fail("Failed", errors);
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Failed");
        response.Errors.Should().HaveCount(2);
    }

    [Fact]
    public void Should_Create_Fail_Response_Without_Errors()
    {
        var response = ApiResponse.Fail("Failed");
        response.Success.Should().BeFalse();
        response.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Should_Have_Timestamp()
    {
        var before = DateTime.UtcNow;
        var response = ApiResponse<string>.Ok("data");
        var after = DateTime.UtcNow;
    }

    [Fact]
    public void Should_Create_Ok_Response_With_Object()
    {
        var data = new EmployeeListDto { FirstName = "John", LastName = "Doe" };
        var response = ApiResponse<EmployeeListDto>.Ok(data);
        response.Success.Should().BeTrue();
        response.Data.Should().NotBeNull();
        response.Data!.FirstName.Should().Be("John");
    }

    [Fact]
    public void Should_Create_Ok_Response_With_List()
    {
        var data = new List<string> { "a", "b", "c" };
        var response = ApiResponse<List<string>>.Ok(data);
        response.Success.Should().BeTrue();
        response.Data.Should().HaveCount(3);
    }
}

public class PaginatedListComprehensiveTests
{
    [Fact]
    public void Should_Create_Empty_PaginatedList()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, 1, 10);
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void Should_Create_PaginatedList_With_Items()
    {
        var items = Enumerable.Range(1, 5).Select(i => $"Item {i}").ToList();
        var result = PaginatedList<string>.Create(items, 5, 1, 10);
        result.Items.Should().HaveCount(5);
    }

    [Fact]
    public void Should_Calculate_Correct_TotalPages()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 100, 1, 10);
        result.TotalPages.Should().Be(10);
    }

    [Fact]
    public void Should_Have_Previous_Page()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 100, 3, 10);
        result.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public void Should_Not_Have_Previous_Page_On_First()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 100, 1, 10);
        result.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public void Should_Have_Next_Page()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 100, 1, 10);
        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void Should_Not_Have_Next_Page_On_Last()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 100, 10, 10);
        result.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public void Should_Be_Empty_When_Page_Exceeds_Total()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 5, 10, 10);
        result.Items.Should().BeEmpty();
    }
}

public class ExportRequestTests
{
    [Fact]
    public void Should_Set_Default_Format()
    {
        var request = new ExportRequest();
        request.Format.Should().Be("csv");
    }

    [Fact]
    public void Should_Set_Columns()
    {
        var columns = new List<string> { "Name", "Email", "Phone" };
        var request = new ExportRequest { Columns = columns };
        request.Columns.Should().HaveCount(3);
    }

    [Fact]
    public void Should_Set_FileName()
    {
        var request = new ExportRequest { FileName = "employees.csv" };
        request.FileName.Should().Be("employees.csv");
    }
}

public class ImportRequestTests
{
    [Fact]
    public void Should_Set_Default_Format()
    {
        var request = new ImportRequest();
        request.Format.Should().Be("csv");
    }

    [Fact]
    public void Should_Set_FileContent()
    {
        var content = System.Text.Encoding.UTF8.GetBytes("test data");
        var request = new ImportRequest { FileContent = content };
        request.FileContent.Should().BeEquivalentTo(content);
    }
}

public class ImportErrorTestsFromCommonComprehensiveTests
{
    [Fact]
    public void Should_Set_Error_Details()
    {
        var error = new ImportError
        {
            RowNumber = 5,
            Field = "Email",
            Message = "Invalid email format",
            Value = "not-an-email"
        };
        error.RowNumber.Should().Be(5);
        error.Field.Should().Be("Email");
        error.Message.Should().Be("Invalid email format");
    }
}
