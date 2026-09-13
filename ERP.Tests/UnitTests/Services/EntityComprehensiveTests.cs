using ERP.Domain.Entities.HR;
using ERP.Domain.Entities.Finance;
using ERP.Domain.Entities.Inventory;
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

public class EntityComprehensiveTests
{
    [Fact]
    public void Department_Should_Have_Default_Values()
    {
        var dept = new Department();
        dept.IsActive.Should().BeTrue();
        dept.EmployeeCount.Should().Be(0);
    }

    [Fact]
    public void Position_Should_Have_Default_Values()
    {
        var pos = new Position();
        pos.IsActive.Should().BeTrue();
        pos.CurrentHeadcount.Should().Be(0);
    }

    [Fact]
    public void Attendance_Should_Have_Default_Values()
    {
        var att = new Attendance();
        att.IsOvertime.Should().BeFalse();
    }

    [Fact]
    public void Leave_Should_Have_Default_Values()
    {
        var leave = new Leave();
        leave.TotalDays.Should().Be(0);
    }

    [Fact]
    public void LeaveType_Should_Have_Default_Values()
    {
        var type = new LeaveType();
        type.IsActive.Should().BeTrue();
        type.DefaultDays.Should().Be(0);
    }

    [Fact]
    public void BenefitType_Should_Have_Default_Values()
    {
        var type = new BenefitType();
        type.IsActive.Should().BeTrue();
    }

    [Fact]
    public void PayrollRecord_Should_Have_Default_Values()
    {
        var record = new PayrollRecord();
        record.BasicSalary.Should().Be(0m);
        record.TotalDeductions.Should().Be(0m);
        record.NetSalary.Should().Be(0m);
    }

    [Fact]
    public void EmployeeBenefit_Should_Have_Default_Values()
    {
        var benefit = new EmployeeBenefit();
        benefit.IsActive.Should().BeTrue();
        benefit.Amount.Should().Be(0m);
    }

    [Fact]
    public void Training_Should_Have_Default_Values()
    {
        var training = new Training();
        training.IsActive.Should().BeTrue();
        training.MaxParticipants.Should().Be(0);
    }

    [Fact]
    public void TrainingEnrollment_Should_Have_Default_Values()
    {
        var enrollment = new TrainingEnrollment();
        enrollment.Status.Should().Be("Enrolled");
    }

    [Fact]
    public void PerformanceReview_Should_Have_Default_Values()
    {
        var review = new PerformanceReview();
        review.OverallRating.Should().Be(0m);
    }

    [Fact]
    public void PerformanceMetric_Should_Have_Default_Values()
    {
        var metric = new PerformanceMetric();
        metric.Score.Should().Be(0m);
        metric.Weight.Should().Be(0m);
    }

    [Fact]
    public void JournalEntry_Should_Have_Default_Values()
    {
        var entry = new JournalEntry();
        entry.TotalDebit.Should().Be(0m);
        entry.TotalCredit.Should().Be(0m);
        entry.Status.Should().Be("Draft");
    }

    [Fact]
    public void JournalEntryLine_Should_Have_Default_Values()
    {
        var line = new JournalEntryLine();
        line.DebitAmount.Should().Be(0m);
        line.CreditAmount.Should().Be(0m);
    }

    [Fact]
    public void Ledger_Should_Have_Default_Values()
    {
        var ledger = new Ledger();
        ledger.DebitAmount.Should().Be(0m);
        ledger.CreditAmount.Should().Be(0m);
        ledger.RunningBalance.Should().Be(0m);
    }

    [Fact]
    public void Budget_Should_Have_Default_Values()
    {
        var budget = new Budget();
        budget.TotalBudget.Should().Be(0m);
        budget.Status.Should().Be("Draft");
    }

    [Fact]
    public void BudgetLine_Should_Have_Default_Values()
    {
        var line = new BudgetLine();
        line.BudgetAmount.Should().Be(0m);
        line.SpentAmount.Should().Be(0m);
    }

    [Fact]
    public void Asset_Should_Have_Default_Values()
    {
        var asset = new Asset();
        asset.PurchasePrice.Should().Be(0m);
        asset.CurrentValue.Should().Be(0m);
        asset.AccumulatedDepreciation.Should().Be(0m);
    }

    [Fact]
    public void DepreciationSchedule_Should_Have_Default_Values()
    {
        var schedule = new DepreciationSchedule();
        schedule.DepreciationAmount.Should().Be(0m);
    }

    [Fact]
    public void Tax_Should_Have_Default_Values()
    {
        var tax = new Tax();
        tax.Rate.Should().Be(0m);
        tax.IsActive.Should().BeTrue();
    }

    [Fact]
    public void TaxTransaction_Should_Have_Default_Values()
    {
        var transaction = new TaxTransaction();
        transaction.TaxAmount.Should().Be(0m);
    }

    [Fact]
    public void Currency_Should_Have_Default_Values()
    {
        var currency = new Currency();
        currency.ExchangeRate.Should().Be(1m);
        currency.IsActive.Should().BeTrue();
    }

    [Fact]
    public void ProductCategory_Should_Have_Default_Values()
    {
        var category = new ProductCategory();
        category.IsActive.Should().BeTrue();
    }

    [Fact]
    public void ProductVariant_Should_Have_Default_Values()
    {
        var variant = new ProductVariant();
        variant.StockQuantity.Should().Be(0);
        variant.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Warehouse_Should_Have_Default_Values()
    {
        var warehouse = new Warehouse();
        warehouse.IsActive.Should().BeTrue();
    }

    [Fact]
    public void WarehouseZone_Should_Have_Default_Values()
    {
        var zone = new WarehouseZone();
        zone.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Stock_Should_Have_Default_Values()
    {
        var stock = new Stock();
        stock.Quantity.Should().Be(0);
        stock.ReservedQuantity.Should().Be(0);
    }

    [Fact]
    public void StockMovement_Should_Have_Default_Values()
    {
        var movement = new StockMovement();
        movement.Quantity.Should().Be(0);
    }

    [Fact]
    public void Batch_Should_Have_Default_Values()
    {
        var batch = new Batch();
        batch.InitialQuantity.Should().Be(0);
        batch.CurrentQuantity.Should().Be(0);
    }

    [Fact]
    public void SerialNumber_Should_Have_Default_Values()
    {
        var serial = new SerialNumber();
        serial.IsActive.Should().BeTrue();
    }
}
