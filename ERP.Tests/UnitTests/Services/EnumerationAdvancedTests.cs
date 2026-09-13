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

public class ApiResponseAdvancedEnumerationTests
{
    [Fact]
    public void ApiResponse_Enum_Filtering()
    {
        var responses = new List<ApiResponse<OrderStatus>>
        {
            ApiResponse<OrderStatus>.Ok(OrderStatus.Pending),
            ApiResponse<OrderStatus>.Ok(OrderStatus.Approved),
            ApiResponse<OrderStatus>.Ok(OrderStatus.Shipped),
            ApiResponse<OrderStatus>.Ok(OrderStatus.Pending)
        };
        var pending = responses.Where(r => r.Data == OrderStatus.Pending).ToList();
        pending.Should().HaveCount(2);
    }
}

public class PaginatedListAdvancedEnumerationTests
{
    [Fact]
    public void PaginatedList_Enum_Grouping()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            Status = i % 2 == 0 ? ProductStatus.Active : ProductStatus.Inactive,
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var grouped = result.Items.GroupBy(p => p.Status).ToList();
        grouped.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedEnumerationTests
{
    [Fact]
    public void ImportError_Enum_Switch()
    {
        var error = new ImportError { RowNumber = 1, Message = "Test" };
        var severity = error.RowNumber switch
        {
            <= 10 => "Low",
            <= 50 => "Medium",
            _ => "High"
        };
        severity.Should().Be("Low");
    }
}

public class DashboardMetricAdvancedEnumerationTests
{
    [Fact]
    public void DashboardMetric_Enum_Distinct()
    {
        var metrics = Enumerable.Range(1, 9).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}",
            Value = i * 1000m,
            Trend = i % 3 == 0 ? MetricTrend.Up : i % 3 == 1 ? MetricTrend.Down : MetricTrend.Stable
        }).ToList();
        var trends = metrics.Select(m => m.Trend).Distinct().ToList();
        trends.Should().HaveCount(3);
    }
}
