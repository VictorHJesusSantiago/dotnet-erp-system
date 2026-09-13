using FluentAssertions;
using ERP.Application.DTOs.Common;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseTests
{
    [Fact]
    public void Should_Create_Success_Response()
    {
        var response = ApiResponse<string>.Ok("data", "Success");
        response.Success.Should().BeTrue();
        response.Data.Should().Be("data");
        response.Message.Should().Be("Success");
        response.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Should_Create_Error_Response()
    {
        var errors = new List<string> { "Error 1", "Error 2" };
        var response = ApiResponse.Fail("Failed", errors);
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Failed");
        response.Errors.Should().HaveCount(2);
    }

    [Fact]
    public void Should_Create_Ok_Response()
    {
        var response = ApiResponse.Ok("Done");
        response.Success.Should().BeTrue();
        response.Message.Should().Be("Done");
    }

    [Fact]
    public void Should_Have_Timestamp()
    {
        var before = DateTime.UtcNow;
        var response = ApiResponse<string>.Ok("data");
        var after = DateTime.UtcNow;
        response.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }
}

public class PaginatedListTests
{
    [Fact]
    public void Should_Create_PaginatedList()
    {
        var items = new List<string> { "a", "b", "c" };
        var result = PaginatedList<string>.Create(items, 3, 1, 10);
        result.Items.Should().HaveCount(3);
        result.TotalCount.Should().Be(3);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public void Should_Calculate_Correct_TotalPages()
    {
        var items = Enumerable.Range(1, 25).Select(i => i.ToString()).ToList();
        var result = PaginatedList<string>.Create(items, 25, 1, 10);
        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public void Should_Have_Previous_Page()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, 2, 10);
        result.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public void Should_Not_Have_Previous_Page_On_First()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, 1, 10);
        result.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public void Should_Have_Next_Page()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 25, 1, 10);
        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void Should_Not_Have_Next_Page_On_Last()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 5, 1, 10);
        result.HasNextPage.Should().BeFalse();
    }
}
