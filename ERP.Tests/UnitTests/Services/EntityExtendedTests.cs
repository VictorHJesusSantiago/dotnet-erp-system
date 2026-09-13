using ERP.Domain.Entities.Sales;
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
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class EntityExtendedTests
{
    [Fact]
    public void Customer_Should_Have_Default_Values()
    {
        var customer = new Customer();
        customer.IsActive.Should().BeTrue();
        customer.TotalSales.Should().Be(0m);
    }

    [Fact]
    public void CustomerContact_Should_Have_Default_Values()
    {
        var contact = new CustomerContact();
        contact.IsPrimary.Should().BeFalse();
    }

    [Fact]
    public void SalesOrder_Should_Have_Default_Values()
    {
        var order = new SalesOrder();
        order.TotalAmount.Should().Be(0m);
        order.Status.Should().Be("Draft");
    }

    [Fact]
    public void SalesOrderItem_Should_Have_Default_Values()
    {
        var item = new SalesOrderItem();
        item.Quantity.Should().Be(0);
        item.UnitPrice.Should().Be(0m);
        item.Discount.Should().Be(0m);
    }

    [Fact]
    public void Quotation_Should_Have_Default_Values()
    {
        var quote = new Quotation();
        quote.TotalAmount.Should().Be(0m);
        quote.Status.Should().Be("Draft");
    }

    [Fact]
    public void QuotationItem_Should_Have_Default_Values()
    {
        var item = new QuotationItem();
        item.Quantity.Should().Be(0);
        item.UnitPrice.Should().Be(0m);
    }

    [Fact]
    public void SalesTarget_Should_Have_Default_Values()
    {
        var target = new SalesTarget();
        target.TargetAmount.Should().Be(0m);
        target.AchievedAmount.Should().Be(0m);
    }

    [Fact]
    public void Commission_Should_Have_Default_Values()
    {
        var commission = new Commission();
        commission.Amount.Should().Be(0m);
    }

    [Fact]
    public void Supplier_Should_Have_Default_Values()
    {
        var supplier = new Supplier();
        supplier.IsActive.Should().BeTrue();
        supplier.TotalPurchases.Should().Be(0m);
    }

    [Fact]
    public void SupplierProduct_Should_Have_Default_Values()
    {
        var product = new SupplierProduct();
        product.UnitPrice.Should().Be(0m);
        product.LeadTimeDays.Should().Be(0);
        product.IsPreferred.Should().BeFalse();
    }

    [Fact]
    public void PurchaseOrder_Should_Have_Default_Values()
    {
        var order = new PurchaseOrder();
        order.TotalAmount.Should().Be(0m);
        order.Status.Should().Be("Draft");
    }

    [Fact]
    public void PurchaseOrderItem_Should_Have_Default_Values()
    {
        var item = new PurchaseOrderItem();
        item.Quantity.Should().Be(0);
        item.UnitPrice.Should().Be(0m);
        item.ReceivedQuantity.Should().Be(0);
    }

    [Fact]
    public void GoodsReceipt_Should_Have_Default_Values()
    {
        var receipt = new GoodsReceipt();
        receipt.Status.Should().Be("Draft");
    }

    [Fact]
    public void GoodsReceiptItem_Should_Have_Default_Values()
    {
        var item = new GoodsReceiptItem();
        item.Quantity.Should().Be(0);
        item.AcceptedQuantity.Should().Be(0);
    }

    [Fact]
    public void PurchaseInvoice_Should_Have_Default_Values()
    {
        var invoice = new PurchaseInvoice();
        invoice.TotalAmount.Should().Be(0m);
        invoice.PaidAmount.Should().Be(0m);
    }

    [Fact]
    public void PurchaseInvoiceItem_Should_Have_Default_Values()
    {
        var item = new PurchaseInvoiceItem();
        item.Quantity.Should().Be(0);
        item.UnitPrice.Should().Be(0m);
    }

    [Fact]
    public void Project_Should_Have_Default_Values()
    {
        var project = new Project();
        project.Status.Should().Be("Planning");
        project.TotalHoursLogged.Should().Be(0m);
        project.TotalExpenses.Should().Be(0m);
    }

    [Fact]
    public void Task_Should_Have_Default_Values()
    {
        var task = new ERP.Domain.Entities.ProjectManagement.Task();
        task.Status.Should().Be("NotStarted");
        task.EstimatedHours.Should().Be(0m);
        task.ActualHours.Should().Be(0m);
    }

    [Fact]
    public void TaskDependency_Should_Have_Default_Values()
    {
        var dep = new TaskDependency();
    }

    [Fact]
    public void Milestone_Should_Have_Default_Values()
    {
        var milestone = new Milestone();
        milestone.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void ProjectResource_Should_Have_Default_Values()
    {
        var resource = new ProjectResource();
        resource.HoursAllocated.Should().Be(0m);
        resource.HoursLogged.Should().Be(0m);
    }

    [Fact]
    public void TimeEntry_Should_Have_Default_Values()
    {
        var entry = new TimeEntry();
        entry.Hours.Should().Be(0m);
        entry.IsBillable.Should().BeFalse();
    }

    [Fact]
    public void ProjectExpense_Should_Have_Default_Values()
    {
        var expense = new ProjectExpense();
        expense.Amount.Should().Be(0m);
    }

    [Fact]
    public void Lead_Should_Have_Default_Values()
    {
        var lead = new Lead();
        lead.Score.Should().Be(0);
        lead.EstimatedValue.Should().Be(0m);
    }

    [Fact]
    public void Opportunity_Should_Have_Default_Values()
    {
        var opp = new Opportunity();
        opp.Amount.Should().Be(0m);
        opp.Probability.Should().Be(0);
    }

    [Fact]
    public void Contact_Should_Have_Default_Values()
    {
        var contact = new Contact();
        contact.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Communication_Should_Have_Default_Values()
    {
        var comm = new Communication();
    }

    [Fact]
    public void Campaign_Should_Have_Default_Values()
    {
        var campaign = new Campaign();
        campaign.Budget.Should().Be(0m);
        campaign.ActualCost.Should().Be(0m);
    }

    [Fact]
    public void SalesPipeline_Should_Have_Default_Values()
    {
        var pipeline = new SalesPipeline();
        pipeline.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Activity_Should_Have_Default_Values()
    {
        var activity = new Activity();
        activity.Status.Should().Be("Planned");
    }
}
