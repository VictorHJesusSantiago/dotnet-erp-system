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

public class ApiResponseAdvancedThenByTests
{
    [Fact]
    public void ThenBy_ApiResponses()
    {
        var responses = new List<ApiResponse<EmployeeListDto>>
        {
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Charlie" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "Alice" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "Bob" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Alice" })
        };
        var sorted = responses.OrderBy(r => r.Data.Department).ThenBy(r => r.Data.FirstName).ToList();
        sorted[0].Data.FirstName.Should().Be("Alice");
        sorted[1].Data.Department.Should().Be("Engineering");
    }
}

public class PaginatedListAdvancedThenByTests
{
    [Fact]
    public void ThenBy_PaginatedList_Items()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product B", Category = "Electronics", UnitPrice = 20m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product A", Category = "Electronics", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU003", Name = "Product C", Category = "Clothing", UnitPrice = 30m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var sorted = result.Items.OrderBy(p => p.Category).ThenBy(p => p.Name).ToList();
        sorted[0].Name.Should().Be("Product C");
        sorted[1].Name.Should().Be("Product A");
    }
}

public class ChartDataAdvancedThenByTests
{
    [Fact]
    public void ThenBy_ChartData_Datasets()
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
        var sorted = chart.Datasets.OrderBy(d => d.Label.Length).ThenBy(d => d.Label).ToList();
        sorted[0].Label.Should().Be("Revenue");
    }
}

public class ImportErrorAdvancedThenByTests
{
    [Fact]
    public void ThenBy_ImportErrors()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 50, Column = "Phone", Message = "Error 50" },
            new() { RowNumber = 10, Column = "Email", Message = "Error 10" },
            new() { RowNumber = 30, Column = "Email", Message = "Error 30" }
        };
        var sorted = errors.OrderBy(e => e.Column).ThenBy(e => e.RowNumber).ToList();
        sorted[0].RowNumber.Should().Be(10);
        sorted[1].RowNumber.Should().Be(30);
        sorted[2].RowNumber.Should().Be(50);
    }
}

public class DashboardMetricAdvancedThenByTests
{
    [Fact]
    public void ThenBy_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m, Color = "green" },
            new() { Title = "Expenses", Value = 80000m, Color = "red" },
            new() { Title = "Profit", Value = 20000m, Color = "green" }
        };
        var sorted = metrics.OrderBy(m => m.Color).ThenByDescending(m => m.Value).ToList();
        sorted[0].Title.Should().Be("Profit");
        sorted[1].Title.Should().Be("Revenue");
    }
}
