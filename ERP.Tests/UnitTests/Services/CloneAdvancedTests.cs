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

public class ApiResponseAdvancedCloneTestsFromCloneAdvancedTests
{
    [Fact]
    public void ApiResponse_Clone()
    {
        var original = ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto
        {
            EmployeeCode = "EMP001",
            FirstName = "Alice",
            Department = "Engineering"
        });
        var clone = ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto
        {
            EmployeeCode = original.Data.EmployeeCode,
            FirstName = original.Data.FirstName,
            Department = original.Data.Department
        });
        clone.Data.EmployeeCode.Should().Be("EMP001");
        clone.Data.FirstName.Should().Be("Alice");
    }
}

public class PaginatedListAdvancedCloneTestsFromCloneAdvancedTests
{
    [Fact]
    public void PaginatedList_Clone()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var original = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var clonedItems = original.Items.Select(p => new ProductListDto
        {
            Id = p.Id, SKU = p.SKU, Name = p.Name, UnitPrice = p.UnitPrice
        }).ToList();
        var clone = PaginatedList<ProductListDto>.Create(clonedItems, original.TotalCount, original.PageIndex, original.PageSize);
        clone.Items.Should().HaveCount(5);
        clone.TotalCount.Should().Be(5);
    }
}

public class ImportErrorAdvancedCloneTestsFromCloneAdvancedTests
{
    [Fact]
    public void ImportError_Clone()
    {
        var original = new ImportError { RowNumber = 10, Column = "Email", Message = "Invalid email" };
        var clone = new ImportError { RowNumber = original.RowNumber, Column = original.Column, Message = original.Message };
        clone.RowNumber.Should().Be(10);
        clone.Message.Should().Be("Invalid email");
    }
}

public class DashboardMetricAdvancedCloneTestsFromCloneAdvancedTests
{
    [Fact]
    public void DashboardMetric_Clone()
    {
        var original = new DashboardMetricDto { Title = "Revenue", Value = 100000m, Color = "green" };
        var clone = new DashboardMetricDto { Title = original.Title, Value = original.Value, Color = original.Color };
        clone.Title.Should().Be("Revenue");
        clone.Value.Should().Be(100000m);
    }
}
