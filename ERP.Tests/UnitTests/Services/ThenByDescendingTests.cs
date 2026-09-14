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

public class ApiResponseAdvancedThenByDescendingTests
{
    [Fact]
    public void ThenByDescending_ApiResponses()
    {
        var responses = new List<ApiResponse<EmployeeListDto>>
        {
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Charlie" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "Alice" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "Bob" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Alice" })
        };
        var sorted = responses.OrderBy(r => r.Data.Department).ThenByDescending(r => r.Data.FirstName).ToList();
        sorted[0].Data.FirstName.Should().Be("Bob");
        sorted[1].Data.FirstName.Should().Be("Alice");
    }
}

public class PaginatedListAdvancedThenByDescendingTests
{
    [Fact]
    public void ThenByDescending_PaginatedList_Items()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product B", Category = "Electronics", UnitPrice = 20m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product A", Category = "Electronics", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU003", Name = "Product C", Category = "Clothing", UnitPrice = 30m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var sorted = result.Items.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice).ToList();
        sorted[0].Name.Should().Be("Product C");
        sorted[1].Name.Should().Be("Product B");
    }
}

public class ImportErrorAdvancedThenByDescendingTests
{
    [Fact]
    public void ThenByDescending_ImportErrors()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 50, Column = "Phone", Message = "Error 50" },
            new() { RowNumber = 10, Column = "Email", Message = "Error 10" },
            new() { RowNumber = 30, Column = "Email", Message = "Error 30" }
        };
        var sorted = errors.OrderBy(e => e.Column).ThenByDescending(e => e.RowNumber).ToList();
        sorted[0].RowNumber.Should().Be(30);
        sorted[1].RowNumber.Should().Be(10);
        sorted[2].RowNumber.Should().Be(50);
    }
}

public class DashboardMetricAdvancedThenByDescendingTests
{
    [Fact]
    public void ThenByDescending_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m, Color = "green" },
            new() { Title = "Expenses", Value = 80000m, Color = "red" },
            new() { Title = "Profit", Value = 20000m, Color = "green" }
        };
        var sorted = metrics.OrderBy(m => m.Color).ThenByDescending(m => m.Value).ToList();
        sorted[0].Title.Should().Be("Revenue");
        sorted[1].Title.Should().Be("Profit");
    }
}
