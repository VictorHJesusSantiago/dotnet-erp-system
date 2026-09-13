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

public class FinancialCalculationsTests
{
    [Fact]
    public void Calculate_Present_Value()
    {
        var futureValue = 100000m;
        var rate = 0.05m;
        var periods = 10;
        var pv = futureValue / (decimal)Math.Pow((double)(1 + rate), periods);
        pv.Should().BeGreaterThan(0);
        pv.Should().BeLessThan(futureValue);
    }

    [Fact]
    public void Calculate_Future_Value()
    {
        var presentValue = 50000m;
        var rate = 0.08m;
        var periods = 5;
        var fv = presentValue * (decimal)Math.Pow((double)(1 + rate), periods);
        fv.Should().BeGreaterThan(presentValue);
    }

    [Fact]
    public void Calculate_Straight_Line_Depreciation()
    {
        var cost = 10000m;
        var salvageValue = 1000m;
        var usefulLife = 5;
        var annualDepreciation = (cost - salvageValue) / usefulLife;
        annualDepreciation.Should().Be(1800m);
    }

    [Fact]
    public void Calculate_Double_Declining_Depreciation()
    {
        var cost = 10000m;
        var usefulLife = 5;
        var rate = 2.0m / usefulLife;
        var firstYearDepreciation = cost * rate;
        firstYearDepreciation.Should().Be(4000m);
    }

    [Fact]
    public void Calculate_WACC()
    {
        var equityWeight = 0.6m;
        var debtWeight = 0.4m;
        var costOfEquity = 0.12m;
        var costOfDebt = 0.06m;
        var taxRate = 0.25m;
        var wacc = (equityWeight * costOfEquity) + (debtWeight * costOfDebt * (1 - taxRate));
        wacc.Should().Be(0.09m);
    }

    [Fact]
    public void Calculate_Debt_To_Equity_Ratio()
    {
        var totalDebt = 200000m;
        var totalEquity = 300000m;
        var ratio = totalDebt / totalEquity;
        ratio.Should().Be(0.6666666666666666666666666667m);
    }

    [Fact]
    public void Calculate_Interes_Coverage_Ratio()
    {
        var ebit = 100000m;
        var interestExpense = 20000m;
        var ratio = ebit / interestExpense;
        ratio.Should().Be(5m);
    }
}

public class TaxCalculationsTests
{
    [Fact]
    public void Calculate_Sales_Tax()
    {
        var subtotal = 1000m;
        var taxRate = 0.08m;
        var tax = subtotal * taxRate;
        tax.Should().Be(80m);
    }

    [Fact]
    public void Calculate_Total_With_Tax()
    {
        var subtotal = 500m;
        var taxRate = 0.10m;
        var total = subtotal * (1 + taxRate);
        total.Should().Be(550m);
    }

    [Fact]
    public void Calculate_Tax_From_Total()
    {
        var total = 1080m;
        var taxRate = 0.08m;
        var taxAmount = total - (total / (1 + taxRate));
        taxAmount.Should().Be(80m);
    }

    [Fact]
    public void Calculate_Discount()
    {
        var price = 100m;
        var discountPercentage = 15m;
        var discount = price * (discountPercentage / 100);
        var finalPrice = price - discount;
        finalPrice.Should().Be(85m);
    }

    [Fact]
    public void Calculate_Profit_Margin()
    {
        var cost = 75m;
        var sellingPrice = 100m;
        var profitMargin = (sellingPrice - cost) / sellingPrice * 100;
        profitMargin.Should().Be(25m);
    }
}

public class CurrencyCalculationsTests
{
    [Fact]
    public void Calculate_Currency_Conversion()
    {
        var amount = 1000m;
        var exchangeRate = 1.25m;
        var converted = amount * exchangeRate;
        converted.Should().Be(1250m);
    }

    [Fact]
    public void Calculate_Markup()
    {
        var cost = 80m;
        var markupPercentage = 25m;
        var sellingPrice = cost * (1 + markupPercentage / 100);
        sellingPrice.Should().Be(100m);
    }

    [Fact]
    public void Calculate_Weighted_Average_Cost()
    {
        var batch1 = new { Quantity = 100, Cost = 10m };
        var batch2 = new { Quantity = 200, Cost = 12m };
        var totalQuantity = batch1.Quantity + batch2.Quantity;
        var totalCost = (batch1.Quantity * batch1.Cost) + (batch2.Quantity * batch2.Cost);
        var weightedAvg = totalCost / totalQuantity;
        weightedAvg.Should().Be(11.333333333333333333333333333m);
    }
}
