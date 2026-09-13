using FluentAssertions;
using ERP.Domain.Common;
using ERP.Domain.Entities.Finance;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Entities.Sales;
using ERP.Domain.Entities.HR;
using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Entities.ProjectManagement;
using ERP.Domain.Entities.CRM;
using ERP.Domain.Entities.UserManagement;
using ERP.Domain.Entities.Manufacturing;
using ERP.Domain.Entities.DocumentManagement;
using ERP.Domain.Entities.Reporting;
using ERP.Domain.Entities.Notification;
using ERP.Domain.Entities.Email;
using ERP.Domain.Entities.Settings;
using ERP.Domain.Entities.Integration;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class DomainEventTests
{
    private class TestDomainEvent : IDomainEvent
    {
        public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
    }

    [Fact]
    public void DomainEvent_Should_Have_OccurredOn()
    {
        var domainEvent = new TestDomainEvent();
        domainEvent.OccurredOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void BaseEntity_Should_Collect_DomainEvents()
    {
        var entity = new ERP.Domain.Entities.Finance.Account();
        entity.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void BaseEntity_Should_Clear_DomainEvents()
    {
        var entity = new ERP.Domain.Entities.Finance.Account();
        entity.ClearDomainEvents();
        entity.DomainEvents.Should().BeEmpty();
    }
}

public class ValueObjectTests
{
    [Fact]
    public void ValueObject_Should_Be_Equal_When_Same_Values()
    {
        var addr1 = new ERP.Domain.ValueObjects.Address("123 Main St", null, "NYC", "NY", "10001", "US");
        var addr2 = new ERP.Domain.ValueObjects.Address("123 Main St", null, "NYC", "NY", "10001", "US");
        addr1.Equals(addr2).Should().BeTrue();
    }

    [Fact]
    public void ValueObject_Should_Not_Be_Equal_When_Different()
    {
        var addr1 = new ERP.Domain.ValueObjects.Address("123 Main St", null, "NYC", "NY", "10001", "US");
        var addr2 = new ERP.Domain.ValueObjects.Address("456 Oak Ave", null, "LA", "CA", "90001", "US");
        addr1.Equals(addr2).Should().BeFalse();
    }

    [Fact]
    public void Money_Should_Be_Equal_When_Same_Values()
    {
        var m1 = new ERP.Domain.ValueObjects.Money(100m, "USD");
        var m2 = new ERP.Domain.ValueObjects.Money(100m, "USD");
        m1.Equals(m2).Should().BeTrue();
    }

    [Fact]
    public void Money_Should_Not_Be_Equal_When_Different_Amount()
    {
        var m1 = new ERP.Domain.ValueObjects.Money(100m, "USD");
        var m2 = new ERP.Domain.ValueObjects.Money(200m, "USD");
        m1.Equals(m2).Should().BeFalse();
    }

    [Fact]
    public void Money_Should_Not_Be_Equal_When_Different_Currency()
    {
        var m1 = new ERP.Domain.ValueObjects.Money(100m, "USD");
        var m2 = new ERP.Domain.ValueObjects.Money(100m, "EUR");
        m1.Equals(m2).Should().BeFalse();
    }

    [Fact]
    public void DateRange_Should_Be_Equal_When_Same_Dates()
    {
        var d1 = new ERP.Domain.ValueObjects.DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        var d2 = new ERP.Domain.ValueObjects.DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        d1.Equals(d2).Should().BeTrue();
    }

    [Fact]
    public void DateRange_Should_Detect_Overlap()
    {
        var d1 = new ERP.Domain.ValueObjects.DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var d2 = new ERP.Domain.ValueObjects.DateRange(new DateTime(2024, 3, 1), new DateTime(2024, 9, 30));
        d1.Overlaps(d2).Should().BeTrue();
    }

    [Fact]
    public void DateRange_Should_Detect_No_Overlap()
    {
        var d1 = new ERP.Domain.ValueObjects.DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 3, 31));
        var d2 = new ERP.Domain.ValueObjects.DateRange(new DateTime(2024, 6, 1), new DateTime(2024, 12, 31));
        d1.Overlaps(d2).Should().BeFalse();
    }
}

public class EntityFactoryTests
{
    [Fact]
    public void Create_Account_With_Defaults()
    {
        var account = new ERP.Domain.Entities.Finance.Account
        {
            Id = Guid.NewGuid(),
            Code = "1001",
            Name = "Cash",
            AccountType = "Asset",
            Currency = "USD",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        account.Code.Should().Be("1001");
        account.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_Product_With_Defaults()
    {
        var product = new ERP.Domain.Entities.Inventory.Product
        {
            Id = Guid.NewGuid(),
            SKU = "SKU001",
            Name = "Widget",
            UnitPrice = 29.99m,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        product.SKU.Should().Be("SKU001");
        product.UnitPrice.Should().Be(29.99m);
    }

    [Fact]
    public void Create_Customer_With_Defaults()
    {
        var customer = new ERP.Domain.Entities.Sales.Customer
        {
            Id = Guid.NewGuid(),
            CustomerCode = "CUST001",
            Name = "Acme Corp",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        customer.CustomerCode.Should().Be("CUST001");
        customer.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_Employee_With_Defaults()
    {
        var employee = new ERP.Domain.Entities.HR.Employee
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        employee.EmployeeCode.Should().Be("EMP001");
        employee.FirstName.Should().Be("John");
    }

    [Fact]
    public void Create_Project_With_Defaults()
    {
        var project = new ERP.Domain.Entities.ProjectManagement.Project
        {
            Id = Guid.NewGuid(),
            ProjectCode = "PRJ001",
            Name = "Website Redesign",
            Status = "Planning",
            CreatedAt = DateTime.UtcNow
        };
        project.ProjectCode.Should().Be("PRJ001");
        project.Status.Should().Be("Planning");
    }

    [Fact]
    public void Create_Lead_With_Defaults()
    {
        var lead = new ERP.Domain.Entities.CRM.Lead
        {
            Id = Guid.NewGuid(),
            Name = "Potential Client",
            Source = "Website",
            Status = "New",
            CreatedAt = DateTime.UtcNow
        };
        lead.Source.Should().Be("Website");
        lead.Status.Should().Be("New");
    }

    [Fact]
    public void Create_WorkOrder_With_Defaults()
    {
        var wo = new ERP.Domain.Entities.Manufacturing.WorkOrder
        {
            Id = Guid.NewGuid(),
            WorkOrderNumber = "WO001",
            Status = "Draft",
            QuantityToProduce = 100,
            CreatedAt = DateTime.UtcNow
        };
        wo.WorkOrderNumber.Should().Be("WO001");
        wo.Status.Should().Be("Draft");
    }

    [Fact]
    public void Create_SalesOrder_With_Defaults()
    {
        var order = new ERP.Domain.Entities.Sales.SalesOrder
        {
            Id = Guid.NewGuid(),
            OrderNumber = "SO001",
            Status = "Draft",
            TotalAmount = 5000m,
            CreatedAt = DateTime.UtcNow
        };
        order.OrderNumber.Should().Be("SO001");
        order.TotalAmount.Should().Be(5000m);
    }

    [Fact]
    public void Create_PurchaseOrder_With_Defaults()
    {
        var order = new ERP.Domain.Entities.SupplyChain.PurchaseOrder
        {
            Id = Guid.NewGuid(),
            OrderNumber = "PO001",
            Status = "Draft",
            TotalAmount = 3000m,
            CreatedAt = DateTime.UtcNow
        };
        order.OrderNumber.Should().Be("PO001");
        order.TotalAmount.Should().Be(3000m);
    }

    [Fact]
    public void Create_Document_With_Defaults()
    {
        var doc = new ERP.Domain.Entities.DocumentManagement.Document
        {
            Id = Guid.NewGuid(),
            FileName = "report.pdf",
            VersionNumber = 1,
            Status = "Draft",
            CreatedAt = DateTime.UtcNow
        };
        doc.FileName.Should().Be("report.pdf");
        doc.VersionNumber.Should().Be(1);
    }

    [Fact]
    public void Create_Dashboard_With_Defaults()
    {
        var dashboard = new ERP.Domain.Entities.Reporting.Dashboard
        {
            Id = Guid.NewGuid(),
            Name = "Main Dashboard",
            IsActive = true,
            IsDefault = false,
            CreatedAt = DateTime.UtcNow
        };
        dashboard.Name.Should().Be("Main Dashboard");
        dashboard.IsActive.Should().BeTrue();
    }
}
