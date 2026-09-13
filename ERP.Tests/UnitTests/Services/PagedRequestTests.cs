using FluentAssertions;
using ERP.Application.DTOs.Common;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class PagedRequestTests
{
    [Fact]
    public void Should_Have_Default_Values()
    {
        var request = new PagedRequest();
        request.Page.Should().Be(1);
        request.PageSize.Should().Be(20);
        request.SortDescending.Should().BeFalse();
    }

    [Fact]
    public void Should_Set_SearchTerm()
    {
        var request = new PagedRequest { SearchTerm = "test" };
        request.SearchTerm.Should().Be("test");
    }

    [Fact]
    public void Should_Set_SortBy()
    {
        var request = new PagedRequest { SortBy = "Name", SortDescending = true };
        request.SortBy.Should().Be("Name");
        request.SortDescending.Should().BeTrue();
    }
}

public class PagedResponseTests
{
    [Fact]
    public void Should_Create_Paged_Response()
    {
        var items = new List<string> { "a", "b" };
        var response = new PagedResponse<string>
        {
            Data = items,
            TotalCount = 10,
            Page = 1,
            PageSize = 5
        };

        response.Data.Should().HaveCount(2);
        response.TotalCount.Should().Be(10);
        response.TotalPages.Should().Be(2);
        response.Success.Should().BeTrue();
    }

    [Fact]
    public void Should_Calculate_Correct_TotalPages()
    {
        var response = new PagedResponse<string>
        {
            TotalCount = 25,
            PageSize = 10
        };
        response.TotalPages.Should().Be(3);
    }
}
