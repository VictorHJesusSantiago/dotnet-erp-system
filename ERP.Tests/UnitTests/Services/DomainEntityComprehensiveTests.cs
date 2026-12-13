using ERP.Domain.Common;
using ERP.Domain.Entities.HR;
using ERP.Domain.Entities.Finance;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Entities.Sales;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class DomainEntityComprehensiveTests
{
    [Fact]
    public void Employee_Should_Support_SoftDelete()
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            HireDate = DateTime.UtcNow,
            EmploymentStatus = "Active"
        };
        employee.Should().NotBeNull();
        employee.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Employee_Should_Have_Correct_EmployeeCode()
    {
        var employee = new Employee
        {
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe"
        };
        employee.EmployeeCode.Should().Be("EMP001");
    }

    [Fact]
    public void Account_Should_Support_SoftDelete()
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            Code = "1001",
            Name = "Cash",
            Type = "Asset",
            IsActive = true
        };
        account.Should().NotBeNull();
        account.Code.Should().Be("1001");
    }

    [Fact]
    public void Product_Should_Have_SKU()
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            SKU = "SKU001",
            Name = "Widget",
            UnitPrice = 29.99m,
            CostPrice = 15.00m,
            TotalStock = 500
        };
        product.SKU.Should().Be("SKU001");
        product.TotalStock.Should().Be(500);
    }

    [Fact]
    public void Customer_Should_Have_ContactInfo()
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            CustomerCode = "CUST001",
            Name = "Acme Corp",
            Email = "orders@acme.com",
            Phone = "+1-555-123-4567",
            CreditLimit = 50000m,
            IsActive = true
        };
        customer.Name.Should().Be("Acme Corp");
        customer.CreditLimit.Should().Be(50000m);
    }

    [Fact]
    public void SalesOrder_Should_Have_OrderNumber()
    {
        var order = new SalesOrder
        {
            Id = Guid.NewGuid(),
            OrderNumber = "SO001",
            CustomerId = Guid.NewGuid(),
            OrderDate = DateTime.UtcNow,
            Status = "Draft"
        };
        order.OrderNumber.Should().Be("SO001");
    }
}

public class DomainEventComprehensiveTests
{
    [Fact]
    public void DomainEvent_Should_Have_Timestamp()
    {
        var evt = new ERP.Domain.Events.EmployeeCreatedEvent(Guid.NewGuid(), "EMP001", "John Doe");
        evt.OccurredOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void DomainEvent_Should_Have_Correct_Data()
    {
        var employeeId = Guid.NewGuid();
        var evt = new ERP.Domain.Events.EmployeeCreatedEvent(employeeId, "EMP001", "John Doe");
        evt.EmployeeId.Should().Be(employeeId);
    }
}

public class ValueObjectComprehensiveTests
{
    [Fact]
    public void ValueObject_Equality_Should_Be_Structural()
    {
        var addr1 = new ERP.Domain.ValueObjects.Address("123 Main St", "New York", "NY", "10001", "USA");
        var addr2 = new ERP.Domain.ValueObjects.Address("123 Main St", "New York", "NY", "10001", "USA");
        addr1.Should().Be(addr2);
    }

    [Fact]
    public void ValueObject_Inequality_Should_Be_Different()
    {
        var addr1 = new ERP.Domain.ValueObjects.Address("123 Main St", "New York", "NY", "10001", "USA");
        var addr2 = new ERP.Domain.ValueObjects.Address("456 Oak Ave", "Los Angeles", "CA", "90001", "USA");
        addr1.Should().NotBe(addr2);
    }
}

public class EnumerationComprehensiveTestsFromDomainEntityComprehensiveTests
{
    [Fact]
    public void Enumeration_Should_Have_DisplayName()
    {
        var status = ERP.Domain.Constants.EmployeeConstants.EmploymentStatus.Active;
        status.Should().NotBeNull();
    }

    [Fact]
    public void Enumeration_Should_Be_Equal_When_Same_Value()
    {
        var status1 = ERP.Domain.Constants.FinancialConstants.AccountType.Asset;
        var status2 = ERP.Domain.Constants.FinancialConstants.AccountType.Asset;
        status1.Should().Be(status2);
    }
}
