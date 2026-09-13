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

public class ApiResponseAdvancedLookupConversionTests
{
    [Fact]
    public void ApiResponse_ToLookup_Conversion()
    {
        var responses = new List<ApiResponse<EmployeeListDto>>
        {
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Alice" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Bob" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "Charlie" })
        };
        var lookup = responses.ToLookup(r => r.Data.Department);
        lookup["HR"].Count().Should().Be(2);
        lookup["Engineering"].Count().Should().Be(1);
    }
}

public class PaginatedListAdvancedLookupConversionTests
{
    [Fact]
    public void PaginatedList_ToLookup_Conversion()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}",
            Category = i % 2 == 0 ? "Electronics" : "Clothing", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var lookup = result.Items.ToLookup(p => p.Category);
        lookup["Electronics"].Count().Should().Be(5);
        lookup["Clothing"].Count().Should().Be(5);
    }
}

public class ImportErrorAdvancedLookupConversionTests
{
    [Fact]
    public void ImportError_ToLookup_Conversion()
    {
        var errors = Enumerable.Range(1, 12).Select(i => new ImportError
        {
            RowNumber = i,
            Column = i % 3 == 0 ? "Email" : i % 3 == 1 ? "Phone" : "Amount",
            Message = $"Error {i}"
        }).ToList();
        var lookup = errors.ToLookup(e => e.Column);
        lookup["Email"].Count().Should().Be(4);
        lookup["Phone"].Count().Should().Be(4);
    }
}

public class DashboardMetricAdvancedLookupConversionTests
{
    [Fact]
    public void DashboardMetric_ToLookup_Conversion()
    {
        var metrics = Enumerable.Range(1, 9).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}", Value = i * 1000m,
            Color = i % 3 == 0 ? "green" : i % 3 == 1 ? "red" : "blue"
        }).ToList();
        var lookup = metrics.ToLookup(m => m.Color);
        lookup["green"].Count().Should().Be(3);
        lookup["red"].Count().Should().Be(3);
    }
}
