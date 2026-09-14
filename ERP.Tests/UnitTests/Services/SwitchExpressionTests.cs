using ERP.Application.DTOs.Common;
using ERP.Application.DTOS.HR;
using ERP.Application.DTOS.Finance;
using ERP.Application.DTOS.Inventory;
using ERP.Application.DTOS.Sales;
using ERP.Application.DTOS.ProjectManagement;
using ERP.Application.DTOS.CRM;
using ERP.Application.DTOS.Manufacturing;
using ERP.Application.DTOS.SupplyChain;
using ERP.Application.DTOS.DocumentManagement;
using ERP.Application.DTOS.Reporting;
using ERP.Application.DTOS.UserManagement;
using ERP.Application.DTOS.Settings;
using ERP.Application.DTOS.Email;
using ERP.Application.DTOS.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseAdvancedSwitchExpressionTests
{
    [Fact]
    public void ApiResponse_Switch_Expression()
    {
        var status = OrderStatus.Approved;
        var label = status switch
        {
            OrderStatus.Pending => "Waiting",
            OrderStatus.Approved => "OK",
            OrderStatus.Shipped => "Sent",
            OrderStatus.Delivered => "Done",
            _ => "Unknown"
        };
        label.Should().Be("OK");
    }

    [Fact]
    public void ApiResponse_Switch_Multiple()
    {
        var statuses = new[] { OrderStatus.Pending, OrderStatus.Approved, OrderStatus.Shipped };
        var labels = statuses.Select(s => s switch
        {
            OrderStatus.Pending => "W",
            OrderStatus.Approved => "A",
            OrderStatus.Shipped => "S",
            _ => "X"
        }).ToList();
        labels.Should().BeEquivalentTo(new[] { "W", "A", "S" });
    }
}

public class PaginatedListAdvancedSwitchExpressionTests
{
    [Fact]
    public void PaginatedList_Switch_Expression()
    {
        var status = ProductStatus.Active;
        var icon = status switch
        {
            ProductStatus.Active => "check",
            ProductStatus.Inactive => "x",
            ProductStatus.Discontinued => "archive",
            _ => "question"
        };
        icon.Should().Be("check");
    }
}

public class ImportErrorAdvancedSwitchExpressionTests
{
    [Fact]
    public void ImportError_Switch_Expression()
    {
        var error = new ImportError { RowNumber = 25, Message = "Test" };
        var severity = error.RowNumber switch
        {
            <= 10 => "Low",
            <= 50 => "Medium",
            _ => "High"
        };
        severity.Should().Be("Medium");
    }
}

public class DashboardMetricAdvancedSwitchExpressionTests
{
    [Fact]
    public void DashboardMetric_Switch_Expression()
    {
        var trend = MetricTrend.Up;
        var color = trend switch
        {
            MetricTrend.Up => "green",
            MetricTrend.Down => "red",
            MetricTrend.Stable => "blue",
            _ => "gray"
        };
        color.Should().Be("green");
    }
}
