using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.CRM;
using ERP.Application.DTOs.Manufacturing;
using ERP.Application.DTOs.SupplyChain;
using ERP.Application.DTOs.DocumentManagement;
using ERP.Application.DTOs.Reporting;
using ERP.Application.DTOs.UserManagement;
using ERP.Application.DTOs.Settings;
using ERP.Application.DTOs.Email;
using ERP.Application.DTOs.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseSpecialCharTests
{
    [Fact]
    public void ApiResponse_Should_Handle_Html_In_Message()
    {
        var response = ApiResponse.Fail("<script>alert('xss')</script>");
        response.Message.Should().Contain("<script>");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Sql_Injection_In_Message()
    {
        var response = ApiResponse.Fail("'; DROP TABLE Users; --");
        response.Message.Should().Contain("DROP TABLE");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Path_Traversal_In_Data()
    {
        var response = ApiResponse<string>.Ok("../../../etc/passwd");
        response.Data.Should().Contain("../");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Unicode_Emojis()
    {
        var response = ApiResponse<string>.Ok("Hello 🌍");
        response.Data.Should().Contain("🌍");
    }
}

public class PaginatedListSpecialCharTests
{
    [Fact]
    public void PaginatedList_Should_Handle_Special_Characters_In_Items()
    {
        var items = new List<string> { "Item with spaces", "Item-with-dashes", "Item_with_underscores", "Item.with.dots" };
        var result = PaginatedList<string>.Create(items, 4, 1, 10);
        result.Items.Should().HaveCount(4);
    }

    [Fact]
    public void PaginatedList_Should_Handle_Html_In_Items()
    {
        var items = new List<string> { "<b>Bold</b>", "<i>Italic</i>", "<a href='test'>Link</a>" };
        var result = PaginatedList<string>.Create(items, 3, 1, 10);
        result.Items.Should().HaveCount(3);
    }
}

public class DtoSpecialCharTests
{
    [Fact]
    public void EmployeeListDto_Should_Handle_Html_In_Name()
    {
        var dto = new EmployeeListDto { FirstName = "<b>John</b>", LastName = "<i>Doe</i>" };
        dto.FirstName.Should().Contain("<b>");
        dto.LastName.Should().Contain("<i>");
    }

    [Fact]
    public void AccountListDto_Should_Handle_Special_Characters_In_Name()
    {
        var dto = new AccountListDto { Name = "Revenue & Expenses (USD)" };
        dto.Name.Should().Contain("&");
        dto.Name.Should().Contain("(");
    }

    [Fact]
    public void ProductListDto_Should_Handle_Special_Characters_In_SKU()
    {
        var dto = new ProductListDto { SKU = "SKU-001_ABC" };
        dto.SKU.Should().Contain("-");
        dto.SKU.Should().Contain("_");
    }

    [Fact]
    public void CustomerListDto_Should_Handle_Html_In_Name()
    {
        var dto = new CustomerListDto { Name = "Acme & Co. <LLC>" };
        dto.Name.Should().Contain("&");
        dto.Name.Should().Contain("<");
    }
}

public class DtoNullSafetyTests
{
    [Fact]
    public void EmployeeListDto_Null_Properties_Should_Be_Handled()
    {
        var dto = new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = null,
            FirstName = null,
            LastName = null,
            Email = null,
            Phone = null,
            Department = null,
            Position = null
        };
        dto.EmployeeCode.Should().BeNull();
        dto.FirstName.Should().BeNull();
    }

    [Fact]
    public void AccountListDto_Null_Properties_Should_Be_Handled()
    {
        var dto = new AccountListDto
        {
            Id = Guid.NewGuid(),
            Code = null,
            Name = null,
            Type = null,
            Currency = null
        };
        dto.Code.Should().BeNull();
        dto.Name.Should().BeNull();
    }

    [Fact]
    public void ProductListDto_Null_Properties_Should_Be_Handled()
    {
        var dto = new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = null,
            Name = null,
            Description = null,
            Category = null,
            Brand = null
        };
        dto.SKU.Should().BeNull();
        dto.Name.Should().BeNull();
    }
}

public class DtoWhitespaceTests
{
    [Fact]
    public void EmployeeListDto_Should_Handle_Whitespace_In_Name()
    {
        var dto = new EmployeeListDto { FirstName = "  John  ", LastName = "  Doe  " };
        dto.FirstName.Should().Contain("John");
        dto.LastName.Should().Contain("Doe");
    }

    [Fact]
    public void AccountListDto_Should_Handle_Whitespace_In_Name()
    {
        var dto = new AccountListDto { Name = "  Cash  " };
        dto.Name.Should().Contain("Cash");
    }

    [Fact]
    public void ProductListDto_Should_Handle_Whitespace_In_Name()
    {
        var dto = new ProductListDto { Name = "  Widget  " };
        dto.Name.Should().Contain("Widget");
    }
}
