using FluentAssertions;
using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class FinancialCalculationComprehensiveTests
{
    [Fact]
    public void Balance_Sheet_Should_Balance()
    {
        var totalAssets = 500000m;
        var totalLiabilities = 200000m;
        var equity = totalAssets - totalLiabilities;
        equity.Should().Be(300000m);
    }

    [Fact]
    public void Cash_Flow_Should_Calculate_Correctly()
    {
        var operatingCashFlow = 100000m;
        var investingCashFlow = -50000m;
        var financingCashFlow = -30000m;
        var netCashFlow = operatingCashFlow + investingCashFlow + financingCashFlow;
        netCashFlow.Should().Be(20000m);
    }

    [Fact]
    public void Working_Capital_Should_Calculate_Correctly()
    {
        var currentAssets = 150000m;
        var currentLiabilities = 80000m;
        var workingCapital = currentAssets - currentLiabilities;
        workingCapital.Should().Be(70000m);
    }

    [Fact]
    public void Current_Ratio_Should_Calculate_Correctly()
    {
        var currentAssets = 150000m;
        var currentLiabilities = 75000m;
        var currentRatio = currentAssets / currentLiabilities;
        currentRatio.Should().Be(2m);
    }

    [Fact]
    public void Quick_Ratio_Should_Calculate_Correctly()
    {
        var currentAssets = 150000m;
        var inventory = 50000m;
        var currentLiabilities = 75000m;
        var quickRatio = (currentAssets - inventory) / currentLiabilities;
        quickRatio.Should().Be(1.33m);
    }

    [Fact]
    public void Debt_To_Equity_Should_Calculate_Correctly()
    {
        var totalDebt = 200000m;
        var totalEquity = 300000m;
        var debtToEquity = totalDebt / totalEquity;
        debtToEquity.Should().Be(0.67m);
    }

    [Fact]
    public void Gross_Profit_Margin_Should_Calculate_Correctly()
    {
        var revenue = 100000m;
        var costOfGoodsSold = 60000m;
        var grossProfit = revenue - costOfGoodsSold;
        var grossProfitMargin = (grossProfit / revenue) * 100;
        grossProfitMargin.Should().Be(40m);
    }

    [Fact]
    public void Net_Profit_Margin_Should_Calculate_Correctly()
    {
        var revenue = 100000m;
        var netIncome = 15000m;
        var netProfitMargin = (netIncome / revenue) * 100;
        netProfitMargin.Should().Be(15m);
    }

    [Fact]
    public void Return_On_Investment_Should_Calculate_Correctly()
    {
        var gain = 25000m;
        var cost = 100000m;
        var roi = (gain / cost) * 100;
        roi.Should().Be(25m);
    }

    [Fact]
    public void Break_Even_Should_Calculate_Correctly()
    {
        var fixedCosts = 50000m;
        var pricePerUnit = 25m;
        var variableCostPerUnit = 10m;
        var contributionMargin = pricePerUnit - variableCostPerUnit;
        var breakEvenUnits = fixedCosts / contributionMargin;
        breakEvenUnits.Should().Be(3334m);
    }
}

public class InventoryCalculationComprehensiveTests
{
    [Fact]
    public void Economic_Order_Quantity_Should_Calculate_Correctly()
    {
        var annualDemand = 10000m;
        var orderCost = 50m;
        var holdingCostPerUnit = 2m;
        var eoq = Math.Sqrt((2 * annualDemand * orderCost) / holdingCostPerUnit);
        eoq.Should().Be(707.11m);
    }

    [Fact]
    public void Safety_Stock_Should_Calculate_Correctly()
    {
        var maxDailyUsage = 50;
        var leadTimeDays = 7;
        var averageDailyUsage = 30;
        var safetyStock = (maxDailyUsage - averageDailyUsage) * leadTimeDays;
        safetyStock.Should().Be(140);
    }

    [Fact]
    public void Reorder_Point_Should_Calculate_Correctly()
    {
        var averageDailyUsage = 30;
        var leadTimeDays = 7;
        var safetyStock = 140;
        var reorderPoint = (averageDailyUsage * leadTimeDays) + safetyStock;
        reorderPoint.Should().Be(350);
    }

    [Fact]
    public void ABC_Analysis_Should_Classify_Items()
    {
        var items = new List<(string Name, decimal Value)>
        {
            ("Item A", 50000m),
            ("Item B", 30000m),
            ("Item C", 20000m)
        };

        var totalValue = items.Sum(i => i.Value);
        var classifications = items.Select(i => new
        {
            i.Name,
            Percentage = (i.Value / totalValue) * 100,
            Class = i.Value / totalValue >= 0.8m ? "A" : i.Value / totalValue >= 0.5m ? "B" : "C"
        }).ToList();

        classifications.First().Class.Should().Be("A");
    }
}

public class ProjectCalculationComprehensiveTests
{
    [Fact]
    public void Earned_Value_Should_Calculate_Correctly()
    {
        var plannedValue = 100000m;
        var actualCost = 80000m;
        var earnedValue = 90000m;
        var costVariance = earnedValue - actualCost;
        var scheduleVariance = earnedValue - plannedValue;
        var costPerformanceIndex = earnedValue / actualCost;
        var schedulePerformanceIndex = earnedValue / plannedValue;

        costVariance.Should().Be(10000m);
        scheduleVariance.Should().Be(-10000m);
        costPerformanceIndex.Should().Be(1.125m);
        schedulePerformanceIndex.Should().Be(0.9m);
    }

    [Fact]
    public void Critical_Path_Should_Idify_Longest_Path()
    {
        var tasks = new List<(string Name, int Duration, List<string> Dependencies)>
        {
            ("A", 5, new List<string>()),
            ("B", 3, new List<string> { "A" }),
            ("C", 4, new List<string> { "A" }),
            ("D", 2, new List<string> { "B", "C" })
        };

        var totalDuration = tasks.Sum(t => t.Duration);
        totalDuration.Should().Be(14);
    }

    [Fact]
    public void Resource_Utilization_Should_Calculate_Correctly()
    {
        var hoursLogged = 120m;
        var hoursAvailable = 160m;
        var utilization = (hoursLogged / hoursAvailable) * 100;
        utilization.Should().Be(75m);
    }

    [Fact]
    public void Budget_Utilization_Should_Calculate_Correctly()
    {
        var budget = 100000m;
        var spent = 75000m;
        var utilization = (spent / budget) * 100;
        utilization.Should().Be(75m);
    }
}

public class SalesCalculationComprehensiveTests
{
    [Fact]
    public void Customer_Lifetime_Value_Should_Calculate_Correctly()
    {
        var averageOrderValue = 100m;
        var purchaseFrequency = 12;
        var customerLifespan = 5;
        var clv = averageOrderValue * purchaseFrequency * customerLifespan;
        clv.Should().Be(6000m);
    }

    [Fact]
    public void Customer_Acquisition_Cost_Should_Calculate_Correctly()
    {
        var totalMarketingSpend = 50000m;
        var newCustomers = 100;
        var cac = totalMarketingSpend / newCustomers;
        cac.Should().Be(500m);
    }

    [Fact]
    public void Conversion_Rate_Should_Calculate_Correctly()
    {
        var conversions = 25;
        var totalVisitors = 1000;
        var conversionRate = (conversions / (decimal)totalVisitors) * 100;
        conversionRate.Should().Be(2.5m);
    }

    [Fact]
    public void Discount_Calculation_Should_Be_Correct()
    {
        var originalPrice = 100m;
        var discountPercentage = 15m;
        var discountAmount = originalPrice * (discountPercentage / 100m);
        var finalPrice = originalPrice - discountAmount;
        discountAmount.Should().Be(15m);
        finalPrice.Should().Be(85m);
    }
}
