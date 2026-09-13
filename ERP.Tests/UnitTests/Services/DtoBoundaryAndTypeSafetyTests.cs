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

public class DtoBoundaryTests
{
    [Fact]
    public void EmployeeListDto_Should_Handle_Max_Length_Name()
    {
        var maxName = new string('A', 100);
        var dto = new EmployeeListDto { FirstName = maxName, LastName = maxName };
        dto.FullName.Should().HaveLength(201);
    }

    [Fact]
    public void AccountListDto_Should_Handle_Max_Balance()
    {
        var dto = new AccountListDto { Balance = decimal.MaxValue };
        dto.Balance.Should().Be(decimal.MaxValue);
    }

    [Fact]
    public void ProductListDto_Should_Handle_Max_Stock()
    {
        var dto = new ProductListDto { TotalStock = int.MaxValue };
        dto.TotalStock.Should().Be(int.MaxValue);
    }

    [Fact]
    public void CustomerListDto_Should_Handle_Max_Credit_Limit()
    {
        var dto = new CustomerListDto { CreditLimit = decimal.MaxValue };
        dto.CreditLimit.Should().Be(decimal.MaxValue);
    }

    [Fact]
    public void ProjectListDto_Should_Handle_Max_Budget()
    {
        var dto = new ProjectListDto { Budget = decimal.MaxValue };
        dto.Budget.Should().Be(decimal.MaxValue);
    }
}

public class DtoTypeSafetyTests
{
    [Fact]
    public void ApiResponse_Should_Be_Type_Safe()
    {
        var intResponse = ApiResponse<int>.Ok(42);
        var stringResponse = ApiResponse<string>.Ok("hello");
        intResponse.Data.Should().BeOfType<int>();
        stringResponse.Data.Should().BeOfType<string>();
    }

    [Fact]
    public void PaginatedList_Should_Be_Type_Safe()
    {
        var intPaged = PaginatedList<int>.Create(new List<int> { 1, 2, 3 }, 10, 1, 5);
        var stringPaged = PaginatedList<string>.Create(new List<string> { "a", "b" }, 10, 1, 5);
        intPaged.Items.Should().AllBeOfType<int>();
        stringPaged.Items.Should().AllBeOfType<string>();
    }

    [Fact]
    public void ChartDatasetDto_Should_Be_Type_Safe()
    {
        var dataset = new ChartDatasetDto
        {
            Label = "Revenue",
            Data = new List<decimal> { 10000m, 12000m }
        };
        dataset.Data.Should().AllBeOfType<decimal>();
    }
}

public class DtoImmutabilityTests
{
    [Fact]
    public void BaseDto_CreatedAt_Can_Be_Set()
    {
        var dto = new BaseDto();
        dto.CreatedAt = DateTime.UtcNow;
        dto.CreatedAt.Should().NotBe(default);
    }

    [Fact]
    public void BaseDto_UpdatedAt_Can_Be_Set()
    {
        var dto = new BaseDto();
        dto.UpdatedAt = DateTime.UtcNow;
        dto.UpdatedAt.Should().NotBe(default);
    }

    [Fact]
    public void EmployeeListDto_Department_Can_Be_Changed()
    {
        var dto = new EmployeeListDto { Department = "Engineering" };
        dto.Department = "HR";
        dto.Department.Should().Be("HR");
    }

    [Fact]
    public void AccountListDto_Balance_Can_Be_Changed()
    {
        var dto = new AccountListDto { Balance = 5000m };
        dto.Balance = 10000m;
        dto.Balance.Should().Be(10000m);
    }
}
