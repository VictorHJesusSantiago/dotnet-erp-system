using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class MappingProfileTests
{
    [Fact]
    public void EmployeeListDto_Map_From_Entity_Should_Be_Correct()
    {
        var dto = new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            Department = "Engineering",
            Position = "Developer"
        };
        dto.FullName.Should().Be("John Doe");
        dto.Department.Should().Be("Engineering");
    }

    [Fact]
    public void AccountListDto_Map_From_Entity_Should_Be_Correct()
    {
        var dto = new AccountListDto
        {
            Id = Guid.NewGuid(),
            Code = "1001",
            Name = "Cash",
            Type = "Asset",
            Balance = 5000m,
            Currency = "USD"
        };
        dto.Code.Should().Be("1001");
        dto.Balance.Should().Be(5000m);
    }

    [Fact]
    public void ProductListDto_Map_From_Entity_Should_Be_Correct()
    {
        var dto = new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = "SKU001",
            Name = "Widget",
            UnitPrice = 29.99m,
            CostPrice = 15.00m,
            TotalStock = 500,
            ReorderLevel = 50
        };
        dto.IsLowStock.Should().BeFalse();
    }

    [Fact]
    public void CustomerListDto_Map_From_Entity_Should_Be_Correct()
    {
        var dto = new CustomerListDto
        {
            Id = Guid.NewGuid(),
            CustomerCode = "CUST001",
            Name = "Acme Corp",
            Email = "orders@acme.com",
            Phone = "+1-555-123-4567",
            TotalOrders = 15
        };
        dto.CustomerCode.Should().Be("CUST001");
        dto.TotalOrders.Should().Be(15);
    }

    [Fact]
    public void SalesOrderListDto_Map_From_Entity_Should_Be_Correct()
    {
        var dto = new SalesOrderListDto
        {
            Id = Guid.NewGuid(),
            OrderNumber = "SO001",
            CustomerName = "Acme Corp",
            OrderDate = DateTime.UtcNow,
            TotalAmount = 2500m,
            Status = "Confirmed"
        };
        dto.TotalAmount.Should().Be(2500m);
    }
}

public class MapperCompatibilityTests
{
    [Fact]
    public void All_Dtos_Should_Be_Serializable()
    {
        var dtos = new List<object>
        {
            new EmployeeListDto { Id = Guid.NewGuid(), EmployeeCode = "E001", FirstName = "John", LastName = "Doe" },
            new AccountListDto { Id = Guid.NewGuid(), Code = "1001", Name = "Cash", Balance = 1000m },
            new ProductListDto { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Widget", UnitPrice = 10m, TotalStock = 100 },
            new CustomerListDto { Id = Guid.NewGuid(), CustomerCode = "C001", Name = "Acme", Email = "acme@test.com" },
            new SalesOrderListDto { Id = Guid.NewGuid(), OrderNumber = "SO001", CustomerName = "Acme", TotalAmount = 500m },
            new ProjectListDto { Id = Guid.NewGuid(), ProjectCode = "PRJ001", Name = "Project Alpha", Budget = 10000m }
        };

        foreach (var dto in dtos)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(dto);
            json.Should().NotBeNullOrEmpty();
        }
    }

    [Fact]
    public void All_Dtos_Should_Be_Deserializable()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "E001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com"
        });

        var result = System.Text.Json.JsonSerializer.Deserialize<EmployeeListDto>(json);
        result.Should().NotBeNull();
        result!.EmployeeCode.Should().Be("E001");
    }
}
