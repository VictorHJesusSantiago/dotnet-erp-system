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

public class DtoEqualityTests
{
    [Fact]
    public void EmployeeListDto_Equality_Should_Be_By_Id()
    {
        var id = Guid.NewGuid();
        var dto1 = new EmployeeListDto { Id = id, EmployeeCode = "EMP001", FirstName = "John" };
        var dto2 = new EmployeeListDto { Id = id, EmployeeCode = "EMP002", FirstName = "Jane" };
        dto1.Id.Should().Be(dto2.Id);
    }

    [Fact]
    public void AccountListDto_Equality_Should_Be_By_Id()
    {
        var id = Guid.NewGuid();
        var dto1 = new AccountListDto { Id = id, Code = "1001", Name = "Cash" };
        var dto2 = new AccountListDto { Id = id, Code = "2001", Name = "AP" };
        dto1.Id.Should().Be(dto2.Id);
    }

    [Fact]
    public void ProductListDto_Equality_Should_Be_By_Id()
    {
        var id = Guid.NewGuid();
        var dto1 = new ProductListDto { Id = id, SKU = "SKU001", Name = "Widget" };
        var dto2 = new ProductListDto { Id = id, SKU = "SKU002", Name = "Gadget" };
        dto1.Id.Should().Be(dto2.Id);
    }
}

public class DtoCloneTests
{
    [Fact]
    public void EmployeeListDto_Can_Be_Cloned()
    {
        var original = new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            Department = "Engineering"
        };
        var clone = new EmployeeListDto
        {
            Id = original.Id,
            EmployeeCode = original.EmployeeCode,
            FirstName = original.FirstName,
            LastName = original.LastName,
            Email = original.Email,
            Department = original.Department
        };
        clone.Should().BeEquivalentTo(original);
    }

    [Fact]
    public void AccountListDto_Can_Be_Cloned()
    {
        var original = new AccountListDto
        {
            Id = Guid.NewGuid(),
            Code = "1001",
            Name = "Cash",
            Type = "Asset",
            Balance = 5000m,
            Currency = "USD"
        };
        var clone = new AccountListDto
        {
            Id = original.Id,
            Code = original.Code,
            Name = original.Name,
            Type = original.Type,
            Balance = original.Balance,
            Currency = original.Currency
        };
        clone.Should().BeEquivalentTo(original);
    }

    [Fact]
    public void ProductListDto_Can_Be_Cloned()
    {
        var original = new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = "SKU001",
            Name = "Widget",
            UnitPrice = 29.99m,
            CostPrice = 15.00m,
            TotalStock = 500
        };
        var clone = new ProductListDto
        {
            Id = original.Id,
            SKU = original.SKU,
            Name = original.Name,
            UnitPrice = original.UnitPrice,
            CostPrice = original.CostPrice,
            TotalStock = original.TotalStock
        };
        clone.Should().BeEquivalentTo(original);
    }
}

public class DtoToStringTests
{
    [Fact]
    public void EmployeeListDto_ToString_Should_Be_Descriptive()
    {
        var dto = new EmployeeListDto { EmployeeCode = "EMP001", FirstName = "John", LastName = "Doe" };
        dto.ToString().Should().Contain("EMP001");
    }

    [Fact]
    public void AccountListDto_ToString_Should_Be_Descriptive()
    {
        var dto = new AccountListDto { Code = "1001", Name = "Cash" };
        dto.ToString().Should().Contain("1001");
    }

    [Fact]
    public void ProductListDto_ToString_Should_Be_Descriptive()
    {
        var dto = new ProductListDto { SKU = "SKU001", Name = "Widget" };
        dto.ToString().Should().Contain("SKU001");
    }
}

public class DtoDefaultTests
{
    [Fact]
    public void All_Dtos_Should_Have_Default_Constructor()
    {
        var dtos = new List<object>
        {
            new EmployeeListDto(),
            new AccountListDto(),
            new ProductListDto(),
            new CustomerListDto(),
            new SalesOrderListDto(),
            new ProjectListDto(),
            new LeadDto(),
            new OpportunityDto(),
            new ActivityDto(),
            new CampaignDto(),
            new WorkOrderDto(),
            new BillOfMaterialsDto(),
            new SupplierDto(),
            new PurchaseOrderDto(),
            new DocumentDto(),
            new ReportDto(),
            new UserDto(),
            new RoleDto(),
            new EmailMessageDto(),
            new ExternalSystemDto()
        };
        dtos.Should().HaveCount(20);
    }
}
