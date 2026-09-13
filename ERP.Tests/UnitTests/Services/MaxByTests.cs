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

public class ApiResponseAdvancedMaxByTests
{
    [Fact]
    public void MaxBy_ApiResponses()
    {
        var responses = new List<ApiResponse<EmployeeListDto>>
        {
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { EmployeeCode = "EMP003", FirstName = "Charlie" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { EmployeeCode = "EMP001", FirstName = "Alice" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { EmployeeCode = "EMP002", FirstName = "Bob" })
        };
        var maxBy = responses.MaxBy(r => r.Data.EmployeeCode);
        maxBy.Data.EmployeeCode.Should().Be("EMP003");
    }
}

public class PaginatedListAdvancedMaxByTests
{
    [Fact]
    public void MaxBy_PaginatedList_Items()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU003", Name = "Product C", UnitPrice = 30m },
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", UnitPrice = 20m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var maxBy = result.Items.MaxBy(p => p.UnitPrice);
        maxBy.SKU.Should().Be("SKU003");
    }
}

public class ChartDataAdvancedMaxByTests
{
    [Fact]
    public void MaxBy_ChartData_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000 } },
                new() { Label = "Expenses", Data = new List<decimal> { 80000, 90000 } },
                new() { Label = "Profit", Data = new List<decimal> { 20000, 30000 } }
            }
        };
        var maxBy = chart.Datasets.MaxBy(d => d.Data.Sum());
        maxBy.Label.Should().Be("Revenue");
    }
}

public class ImportErrorAdvancedMaxByTests
{
    [Fact]
    public void MaxBy_ImportErrors()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 50, Column = "Phone", Message = "Error 50" },
            new() { RowNumber = 10, Column = "Email", Message = "Error 10" },
            new() { RowNumber = 30, Column = "Amount", Message = "Error 30" }
        };
        var maxBy = errors.MaxBy(e => e.RowNumber);
        maxBy.RowNumber.Should().Be(50);
    }
}

public class DashboardMetricAdvancedMaxByTests
{
    [Fact]
    public void MaxBy_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        var maxBy = metrics.MaxBy(m => m.Value);
        maxBy.Title.Should().Be("Revenue");
    }
}
