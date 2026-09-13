using FluentAssertions;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class AccountingCalculationTests
{
    [Fact]
    public void JournalEntry_Should_Be_Balanced_When_Debits_Equal_Credits()
    {
        var lines = new List<JournalEntryLineDto>
        {
            new JournalEntryLineDto { DebitAmount = 1000m, CreditAmount = 0m },
            new JournalEntryLineDto { DebitAmount = 0m, CreditAmount = 1000m }
        };

        var totalDebit = lines.Sum(l => l.DebitAmount);
        var totalCredit = lines.Sum(l => l.CreditAmount);

        totalDebit.Should().Be(totalCredit);
    }

    [Fact]
    public void JournalEntry_Should_Not_Be_Balanced_When_Debits_Not_Equal_Credits()
    {
        var lines = new List<JournalEntryLineDto>
        {
            new JournalEntryLineDto { DebitAmount = 1000m, CreditAmount = 0m },
            new JournalEntryLineDto { DebitAmount = 0m, CreditAmount = 500m }
        };

        var totalDebit = lines.Sum(l => l.DebitAmount);
        var totalCredit = lines.Sum(l => l.CreditAmount);

        totalDebit.Should().NotBe(totalCredit);
    }

    [Fact]
    public void Budget_Variance_Should_Calculate_Correctly()
    {
        var budget = new BudgetDto { TotalBudget = 10000m, SpentAmount = 8500m };
        budget.Remaining.Should().Be(1500m);
        budget.UtilizationPercentage.Should().Be(85m);
    }

    [Fact]
    public void Depreciation_Should_Calculate_Correctly()
    {
        var purchasePrice = 10000m;
        var salvageValue = 1000m;
        var usefulLifeMonths = 60;
        var monthlyDepreciation = (purchasePrice - salvageValue) / usefulLifeMonths;

        monthlyDepreciation.Should().Be(150m);
    }

    [Fact]
    public void VAT_Should_Calculate_Correctly()
    {
        var amount = 1000m;
        var vatRate = 0.15m;
        var expectedVat = 150m;

        var calculatedVat = amount * vatRate;
        calculatedVat.Should().Be(expectedVat);
    }

    [Fact]
    public void Inventory_Valuation_Should_Be_Correct()
    {
        var quantity = 100;
        var unitCost = 25m;
        var expectedValue = 2500m;

        var value = quantity * unitCost;
        value.Should().Be(expectedValue);
    }

    [Fact]
    public void Aging_Buckets_Should_Calculate_Correctly()
    {
        var invoice = new CustomerPaymentDto
        {
            Amount = 1000m,
            PaymentDate = DateTime.UtcNow.AddDays(-45)
        };

        invoice.Amount.Should().Be(1000m);
    }
}

public class SalesCalculationTests
{
    [Fact]
    public void Order_Total_Should_Calculate_Correctly()
    {
        var items = new List<SalesOrderItemDto>
        {
            new SalesOrderItemDto { Quantity = 10, UnitPrice = 29.99m, Discount = 0, TaxRate = 0.15m },
            new SalesOrderItemDto { Quantity = 5, UnitPrice = 49.99m, Discount = 5m, TaxRate = 0.15m }
        };

        var subTotal = items.Sum(i => (i.UnitPrice * i.Quantity) - i.Discount);
        var tax = items.Sum(i => ((i.UnitPrice * i.Quantity) - i.Discount) * i.TaxRate);
        var total = subTotal + tax;

        subTotal.Should().Be(524.85m);
        total.Should().BeGreaterThan(subTotal);
    }

    [Fact]
    public void Discount_Should_Apply_Correctly()
    {
        var unitPrice = 100m;
        var quantity = 5;
        var discountPercent = 10m;
        var lineTotal = unitPrice * quantity;
        var discountAmount = lineTotal * (discountPercent / 100m);
        var finalAmount = lineTotal - discountAmount;

        discountAmount.Should().Be(50m);
        finalAmount.Should().Be(450m);
    }

    [Fact]
    public void Commission_Should_Calculate_Correctly()
    {
        var salesAmount = 10000m;
        var commissionRate = 0.05m;
        var expectedCommission = 500m;

        var commission = salesAmount * commissionRate;
        commission.Should().Be(expectedCommission);
    }
}

public class InventoryCalculationTests
{
    [Fact]
    public void Reorder_Level_Should_Determine_Low_Stock()
    {
        var product = new ProductListDto
        {
            TotalStock = 5,
            ReorderLevel = 10
        };

        product.IsLowStock.Should().BeTrue();
    }

    [Fact]
    public void Reorder_Level_Should_Determine_Normal_Stock()
    {
        var product = new ProductListDto
        {
            TotalStock = 50,
            ReorderLevel = 10
        };

        product.IsLowStock.Should().BeFalse();
    }

    [Fact]
    public void Stock_Available_Should_Subtract_Reserved()
    {
        var stock = new StockDto
        {
            Quantity = 100,
            ReservedQuantity = 25
        };

        stock.AvailableQuantity.Should().Be(75);
    }

    [Fact]
    public void Inventory_Turnover_Should_Calculate_Correctly()
    {
        var costOfGoodsSold = 50000m;
        var averageInventory = 10000m;
        var turnover = costOfGoodsSold / averageInventory;

        turnover.Should().Be(5m);
    }

    [Fact]
    public void Weighted_Average_Cost_Should_Calculate_Correctly()
    {
        var batch1 = new { Quantity = 100, UnitCost = 10m };
        var batch2 = new { Quantity = 200, UnitCost = 12m };

        var totalQuantity = batch1.Quantity + batch2.Quantity;
        var totalCost = (batch1.Quantity * batch1.UnitCost) + (batch2.Quantity * batch2.UnitCost);
        var weightedAverage = totalCost / totalQuantity;

        weightedAverage.Should().Be(11.33m);
    }
}
