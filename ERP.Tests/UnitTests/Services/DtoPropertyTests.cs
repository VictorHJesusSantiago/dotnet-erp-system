using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class DtoPropertyDefaultTests
{
    [Fact]
    public void EmployeeListDto_Has_Correct_Defaults()
    {
        var dto = new EmployeeListDto();
        dto.Id.Should().BeEmpty();
        dto.EmployeeCode.Should().BeNull();
        dto.FirstName.Should().BeNull();
        dto.LastName.Should().BeNull();
        dto.Email.Should().BeNull();
        dto.Phone.Should().BeNull();
        dto.Department.Should().BeNull();
        dto.Position.Should().BeNull();
        dto.HireDate.Should().Be(default);
        dto.Status.Should().BeNull();
    }

    [Fact]
    public void AccountListDto_Has_Correct_Defaults()
    {
        var dto = new AccountListDto();
        dto.Id.Should().BeEmpty();
        dto.Code.Should().BeNull();
        dto.Name.Should().BeNull();
        dto.Type.Should().BeNull();
        dto.Balance.Should().Be(0m);
        dto.Currency.Should().BeNull();
        dto.IsActive.Should().BeFalse();
    }

    [Fact]
    public void ProductListDto_Has_Correct_Defaults()
    {
        var dto = new ProductListDto();
        dto.Id.Should().BeEmpty();
        dto.SKU.Should().BeNull();
        dto.Name.Should().BeNull();
        dto.UnitPrice.Should().Be(0m);
        dto.CostPrice.Should().Be(0m);
        dto.TotalStock.Should().Be(0);
        dto.ReorderLevel.Should().Be(0);
    }

    [Fact]
    public void CustomerListDto_Has_Correct_Defaults()
    {
        var dto = new CustomerListDto();
        dto.Id.Should().BeEmpty();
        dto.CustomerCode.Should().BeNull();
        dto.Name.Should().BeNull();
        dto.Email.Should().BeNull();
        dto.Phone.Should().BeNull();
        dto.TotalOrders.Should().Be(0);
        dto.TotalSpent.Should().Be(0m);
        dto.IsActive.Should().BeFalse();
    }

    [Fact]
    public void SalesOrderListDto_Has_Correct_Defaults()
    {
        var dto = new SalesOrderListDto();
        dto.Id.Should().BeEmpty();
        dto.OrderNumber.Should().BeNull();
        dto.CustomerName.Should().BeNull();
        dto.OrderDate.Should().Be(default);
        dto.TotalAmount.Should().Be(0m);
        dto.Status.Should().BeNull();
    }

    [Fact]
    public void ProjectListDto_Has_Correct_Defaults()
    {
        var dto = new ProjectListDto();
        dto.Id.Should().BeEmpty();
        dto.ProjectCode.Should().BeNull();
        dto.Name.Should().BeNull();
        dto.Budget.Should().BeNull();
        dto.StartDate.Should().BeNull();
        dto.EndDate.Should().BeNull();
        dto.Status.Should().BeNull();
        dto.TotalTasks.Should().Be(0);
        dto.CompletedTasks.Should().Be(0);
        dto.SpentAmount.Should().Be(0m);
    }
}

public class DtoPropertySetterTests
{
    [Fact]
    public void EmployeeListDto_Can_Set_All_Properties()
    {
        var dto = new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP999",
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@test.com",
            Phone = "+1-555-999-9999",
            Department = "HR",
            Position = "Manager",
            HireDate = new DateTime(2020, 6, 15),
            Status = "Active"
        };
        dto.EmployeeCode.Should().Be("EMP999");
        dto.Status.Should().Be("Active");
    }

    [Fact]
    public void AccountListDto_Can_Set_All_Properties()
    {
        var dto = new AccountListDto
        {
            Id = Guid.NewGuid(),
            Code = "5001",
            Name = "Revenue",
            Type = "Income",
            Balance = 75000m,
            Currency = "EUR",
            IsActive = true
        };
        dto.Type.Should().Be("Income");
        dto.IsActive.Should().BeTrue();
    }

    [Fact]
    public void ProductListDto_Can_Set_All_Properties()
    {
        var dto = new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = "SKU999",
            Name = "Premium Product",
            Description = "A premium product",
            UnitPrice = 99.99m,
            CostPrice = 49.99m,
            TotalStock = 100,
            ReorderLevel = 20,
            Category = "Electronics",
            Brand = "TechBrand",
            IsActive = true
        };
        dto.SKU.Should().Be("SKU999");
        dto.IsLowStock.Should().BeFalse();
    }
}
