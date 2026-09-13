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

public class ApiResponseAdvancedGroupJoinTests
{
    [Fact]
    public void ApiResponse_GroupJoin()
    {
        var departments = new List<string> { "HR", "Engineering", "Sales" };
        var employees = new List<ApiResponse<EmployeeListDto>>
        {
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Alice" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Bob" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "Charlie" })
        };
        var joined = departments.GroupJoin(
            employees,
            d => d,
            e => e.Data.Department,
            (d, emps) => new { Department = d, Employees = emps.Select(e => e.Data.FirstName).ToList() }
        ).ToList();
        joined.Should().HaveCount(3);
        joined.First(d => d.Department == "HR").Employees.Should().HaveCount(2);
        joined.First(d => d.Department == "Engineering").Employees.Should().HaveCount(1);
        joined.First(d => d.Department == "Sales").Employees.Should().BeEmpty();
    }
}

public class PaginatedListAdvancedGroupJoinTests
{
    [Fact]
    public void PaginatedList_GroupJoin()
    {
        var categories = new List<string> { "Electronics", "Clothing", "Food" };
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Laptop", Category = "Electronics", UnitPrice = 1000m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Shirt", Category = "Clothing", UnitPrice = 50m },
            new() { Id = Guid.NewGuid(), SKU = "SKU003", Name = "Phone", Category = "Electronics", UnitPrice = 500m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var joined = categories.GroupJoin(
            result.Items,
            c => c,
            p => p.Category,
            (c, prods) => new { Category = c, Count = prods.Count() }
        ).ToList();
        joined.First(c => c.Category == "Electronics").Count.Should().Be(2);
        joined.First(c => c.Category == "Food").Count.Should().Be(0);
    }
}

public class ImportErrorAdvancedGroupJoinTests
{
    [Fact]
    public void ImportError_GroupJoin()
    {
        var columns = new List<string> { "Email", "Phone", "Amount" };
        var errors = Enumerable.Range(1, 9).Select(i => new ImportError
        {
            RowNumber = i,
            Column = i % 3 == 0 ? "Email" : i % 3 == 1 ? "Phone" : "Amount",
            Message = $"Error {i}"
        }).ToList();
        var joined = columns.GroupJoin(
            errors,
            c => c,
            e => e.Column,
            (c, errs) => new { Column = c, ErrorCount = errs.Count() }
        ).ToList();
        joined.Should().HaveCount(3);
        joined.All(c => c.ErrorCount == 3).Should().BeTrue();
    }
}

public class DashboardMetricAdvancedGroupJoinTests
{
    [Fact]
    public void DashboardMetric_GroupJoin()
    {
        var colors = new List<string> { "green", "red", "blue" };
        var metrics = Enumerable.Range(1, 9).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}", Value = i * 1000m,
            Color = i % 3 == 0 ? "green" : i % 3 == 1 ? "red" : "blue"
        }).ToList();
        var joined = colors.GroupJoin(
            metrics,
            c => c,
            m => m.Color,
            (c, mets) => new { Color = c, Count = mets.Count() }
        ).ToList();
        joined.All(c => c.Count == 3).Should().BeTrue();
    }
}
