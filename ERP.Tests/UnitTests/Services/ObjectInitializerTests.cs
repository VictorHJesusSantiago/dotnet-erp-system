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

public class ApiResponseAdvancedObjectInitializerTests
{
    [Fact]
    public void ApiResponse_ObjectInitializer()
    {
        var response = new ApiResponse<EmployeeListDto>
        {
            Success = true,
            Data = new EmployeeListDto
            {
                EmployeeCode = "EMP001",
                FirstName = "Alice",
                LastName = "Smith",
                Department = "Engineering"
            }
        };
        response.Data.EmployeeCode.Should().Be("EMP001");
        response.Success.Should().BeTrue();
    }
}

public class PaginatedListAdvancedObjectInitializerTests
{
    [Fact]
    public void PaginatedList_ObjectInitializer()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            Description = $"Description for product {i}",
            UnitPrice = i * 10m,
            Category = "General",
            StockQuantity = i * 100
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        result.Items[0].Description.Should().Be("Description for product 1");
    }
}

public class ImportErrorAdvancedObjectInitializerTests
{
    [Fact]
    public void ImportError_ObjectInitializer()
    {
        var error = new ImportError
        {
            RowNumber = 42,
            Column = "Email",
            Message = "Invalid format",
            Severity = "High",
            CellValue = "not-an-email"
        };
        error.Severity.Should().Be("High");
        error.CellValue.Should().Be("not-an-email");
    }
}

public class DashboardMetricAdvancedObjectInitializerTests
{
    [Fact]
    public void DashboardMetric_ObjectInitializer()
    {
        var metric = new DashboardMetricDto
        {
            Title = "Revenue",
            Value = 100000m,
            PreviousValue = 80000m,
            Trend = MetricTrend.Up,
            Color = "green",
            Icon = "trending-up"
        };
        metric.Trend.Should().Be(MetricTrend.Up);
        metric.Icon.Should().Be("trending-up");
    }
}
