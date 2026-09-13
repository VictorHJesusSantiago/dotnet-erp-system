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

public class ApiResponseAdvancedDistinctByTests
{
    [Fact]
    public void DistinctBy_ApiResponse()
    {
        var responses = new List<ApiResponse<EmployeeListDto>>
        {
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Alice" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Bob" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "Charlie" })
        };
        var distinct = responses.DistinctBy(r => r.Data.Department).ToList();
        distinct.Should().HaveCount(2);
    }
}

public class PaginatedListAdvancedDistinctByTests
{
    [Fact]
    public void DistinctBy_PaginatedList()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", Category = "Electronics", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", Category = "Electronics", UnitPrice = 20m },
            new() { Id = Guid.NewGuid(), SKU = "SKU003", Name = "Product C", Category = "Clothing", UnitPrice = 30m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var distinct = result.Items.DistinctBy(p => p.Category).ToList();
        distinct.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedDistinctByTests
{
    [Fact]
    public void DistinctBy_ImportError()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 10, Column = "Email", Message = "Error 1" },
            new() { RowNumber = 20, Column = "Email", Message = "Error 2" },
            new() { RowNumber = 30, Column = "Phone", Message = "Error 3" }
        };
        var distinct = errors.DistinctBy(e => e.Column).ToList();
        distinct.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedDistinctByTests
{
    [Fact]
    public void DistinctBy_DashboardMetric()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m, Color = "green" },
            new() { Title = "Expenses", Value = 80000m, Color = "red" },
            new() { Title = "Profit", Value = 20000m, Color = "green" }
        };
        var distinct = metrics.DistinctBy(m => m.Color).ToList();
        distinct.Should().HaveCount(2);
    }
}
