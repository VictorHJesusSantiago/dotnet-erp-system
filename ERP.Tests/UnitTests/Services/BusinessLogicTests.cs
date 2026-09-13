using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class BusinessLogicCalculationTests
{
    [Fact]
    public void Calculate_Inventory_Turnover_Rate()
    {
        var cogs = 500000m;
        var avgInventory = 100000m;
        var turnoverRate = cogs / avgInventory;
        turnoverRate.Should().Be(5m);
    }

    [Fact]
    public void Calculate_Days_Sales_Outstanding()
    {
        var accountsReceivable = 75000m;
        var dailySales = 5000m;
        var dso = accountsReceivable / dailySales;
        dso.Should().Be(15);
    }

    [Fact]
    public void Calculate_Current_Ratio()
    {
        var currentAssets = 200000m;
        var currentLiabilities = 100000m;
        var ratio = currentAssets / currentLiabilities;
        ratio.Should().Be(2m);
    }

    [Fact]
    public void Calculate_Quick_Ratio()
    {
        var cash = 50000m;
        var accountsReceivable = 75000m;
        var currentLiabilities = 100000m;
        var ratio = (cash + accountsReceivable) / currentLiabilities;
        ratio.Should().Be(1.25m);
    }

    [Fact]
    public void Calculate_Gross_Margin_Percentage()
    {
        var revenue = 200000m;
        var cogs = 120000m;
        var grossMargin = (revenue - cogs) / revenue * 100;
        grossMargin.Should().Be(40m);
    }

    [Fact]
    public void Calculate_Net_Margin_Percentage()
    {
        var revenue = 500000m;
        var netIncome = 75000m;
        var netMargin = netIncome / revenue * 100;
        netMargin.Should().Be(15m);
    }

    [Fact]
    public void Calculate_ROI()
    {
        var gain = 150000m;
        var cost = 100000m;
        var roi = (gain - cost) / cost * 100;
        roi.Should().Be(50m);
    }

    [Fact]
    public void Calculate_Break_Even_Units()
    {
        var fixedCosts = 100000m;
        var pricePerUnit = 50m;
        var variableCostPerUnit = 30m;
        var contributionMargin = pricePerUnit - variableCostPerUnit;
        var breakEvenUnits = fixedCosts / contributionMargin;
        breakEvenUnits.Should().Be(5000);
    }

    [Fact]
    public void Calculate_Working_Capital()
    {
        var currentAssets = 300000m;
        var currentLiabilities = 150000m;
        var workingCapital = currentAssets - currentLiabilities;
        workingCapital.Should().Be(150000m);
    }

    [Fact]
    public void Calculate_Inventory_Turnover_In_Days()
    {
        var daysInPeriod = 365;
        var turnoverRate = 6m;
        var days = daysInPeriod / turnoverRate;
        days.Should().Be(60.833333333333333333333333333m);
    }
}

public class SalesMetricsTests
{
    [Fact]
    public void Calculate_Customer_Lifetime_Value()
    {
        var avgOrderValue = 250m;
        var purchaseFrequency = 12m;
        var customerLifespan = 5m;
        var clv = avgOrderValue * purchaseFrequency * customerLifespan;
        clv.Should().Be(15000m);
    }

    [Fact]
    public void Calculate_Conversion_Rate()
    {
        var conversions = 150m;
        var totalLeads = 1000m;
        var conversionRate = conversions / totalLeads * 100;
        conversionRate.Should().Be(15m);
    }

    [Fact]
    public void Calculate_Cost_Per_Acquisition()
    {
        var totalMarketingSpend = 50000m;
        var newCustomers = 200m;
        var cpa = totalMarketingSpend / newCustomers;
        cpa.Should().Be(250m);
    }

    [Fact]
    public void Calculate_Repeat_Rate()
    {
        var repeatCustomers = 300m;
        var totalCustomers = 500m;
        var repeatRate = repeatCustomers / totalCustomers * 100;
        repeatRate.Should().Be(60m);
    }

    [Fact]
    public void Calculate_Churn_Rate()
    {
        var customersLost = 50m;
        var totalCustomersAtStart = 500m;
        var churnRate = customersLost / totalCustomersAtStart * 100;
        churnRate.Should().Be(10m);
    }
}

public class InventoryMetricsTests
{
    [Fact]
    public void Calculate_Safety_Stock()
    {
        var maxDailyUsage = 100m;
        var leadTimeDays = 14;
        var safetyFactor = 1.65m;
        var avgDailyUsage = 50m;
        var safetyStock = safetyFactor * (maxDailyUsage - avgDailyUsage) * leadTimeDays;
        safetyStock.Should().Be(1155m);
    }

    [Fact]
    public void Calculate_Reorder_Point()
    {
        var avgDailyUsage = 50m;
        var leadTimeDays = 14;
        var safetyStock = 200m;
        var reorderPoint = (avgDailyUsage * leadTimeDays) + safetyStock;
        reorderPoint.Should().Be(900m);
    }

    [Fact]
    public void Calculate_Economic_Order_Quantity()
    {
        var annualDemand = 10000m;
        var orderCost = 100m;
        var holdingCostPerUnit = 2m;
        var eoq = Math.Sqrt((2 * annualDemand * orderCost) / holdingCostPerUnit);
        eoq.Should().Be(1000m);
    }

    [Fact]
    public void Calculate_Stock_Coverage_Ratio()
    {
        var currentStock = 5000m;
        var dailySales = 100m;
        var coverageDays = currentStock / dailySales;
        coverageDays.Should().Be(50);
    }
}
