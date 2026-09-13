using FluentAssertions;
using ERP.Domain.Entities.Finance;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Entities.Sales;
using ERP.Domain.Entities.HR;
using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Entities.ProjectManagement;
using ERP.Domain.Entities.CRM;
using ERP.Domain.Entities.UserManagement;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class EntityTests
{
    [Fact]
    public void Account_Should_Have_Default_Values()
    {
        var account = new Account();
        account.IsActive.Should().BeTrue();
        account.Balance.Should().Be(0m);
        account.Currency.Should().Be("USD");
    }

    [Fact]
    public void Product_Should_Have_Default_Values()
    {
        var product = new Product();
        product.IsActive.Should().BeTrue();
        product.TotalStock.Should().Be(0);
        product.Currency.Should().Be("USD");
    }

    [Fact]
    public void Customer_Should_Have_Default_Values()
    {
        var customer = new Customer();
        customer.IsActive.Should().BeTrue();
        customer.TotalSales.Should().Be(0m);
        customer.OutstandingBalance.Should().Be(0m);
    }

    [Fact]
    public void Employee_Should_Have_Default_Values()
    {
        var employee = new Employee();
        employee.IsActive.Should().BeTrue();
        employee.IsArchived.Should().BeFalse();
    }

    [Fact]
    public void SalesOrder_Should_Have_Default_Values()
    {
        var order = new SalesOrder();
        order.Status.Should().Be("Draft");
        order.TotalAmount.Should().Be(0m);
    }

    [Fact]
    public void PurchaseOrder_Should_Have_Default_Values()
    {
        var order = new PurchaseOrder();
        order.Status.Should().Be("Draft");
        order.TotalAmount.Should().Be(0m);
    }

    [Fact]
    public void Project_Should_Have_Default_Values()
    {
        var project = new Project();
        project.Status.Should().Be("Planning");
        project.Budget.Should().BeNull();
    }

    [Fact]
    public void Lead_Should_Have_Default_Values()
    {
        var lead = new Lead();
        lead.Status.Should().Be("New");
        lead.Score.Should().Be(0);
    }

    [Fact]
    public void Opportunity_Should_Have_Default_Values()
    {
        var opportunity = new Opportunity();
        opportunity.Stage.Should().Be("Prospecting");
        opportunity.Amount.Should().Be(0m);
    }

    [Fact]
    public void WorkOrder_Should_Have_Default_Values()
    {
        var workOrder = new ERP.Domain.Entities.Manufacturing.WorkOrder();
        workOrder.Status.Should().Be("Draft");
        workOrder.QuantityProduced.Should().Be(0);
    }

    [Fact]
    public void JournalEntry_Should_Have_Default_Values()
    {
        var entry = new JournalEntry();
        entry.Status.Should().Be("Draft");
        entry.TotalDebit.Should().Be(0m);
        entry.TotalCredit.Should().Be(0m);
    }

    [Fact]
    public void StockMovement_Should_Have_Default_Values()
    {
        var movement = new ERP.Domain.Entities.Inventory.StockMovement();
        movement.Quantity.Should().Be(0);
    }
}
