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

public class ApiResponseAdvancedStringInterpolationTests
{
    [Fact]
    public void ApiResponse_String_Interpolation()
    {
        var response = ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto
        {
            EmployeeCode = "EMP001",
            FirstName = "Alice",
            Department = "Engineering"
        });
        var message = $"Employee {response.Data.FirstName} ({response.Data.EmployeeCode}) works in {response.Data.Department}";
        message.Should().Be("Employee Alice (EMP001) works in Engineering");
    }
}

public class PaginatedListAdvancedStringInterpolationTests
{
    [Fact]
    public void PaginatedList_String_Interpolation()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var message = $"Page {result.PageIndex} of {result.TotalPages} ({result.TotalCount} items)";
        message.Should().Be("Page 1 of 1 (5 items)");
    }
}

public class ImportErrorAdvancedStringInterpolationTests
{
    [Fact]
    public void ImportError_String_Interpolation()
    {
        var error = new ImportError { RowNumber = 42, Column = "Email", Message = "Invalid format" };
        var message = $"Error at row {error.RowNumber}, column {error.Column}: {error.Message}";
        message.Should().Be("Error at row 42, column Email: Invalid format");
    }
}

public class DashboardMetricAdvancedStringInterpolationTests
{
    [Fact]
    public void DashboardMetric_String_Interpolation()
    {
        var metric = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        var message = $"{metric.Title}: {metric.Value:C}";
        message.Should().Contain("Revenue");
        message.Should().Contain("100");
    }
}
