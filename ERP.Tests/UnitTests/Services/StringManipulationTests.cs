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

public class ApiResponseAdvancedStringManipulationTests
{
    [Fact]
    public void ApiResponse_String_Contains()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<string>.Ok($"Employee_{i:D3}_Department")).ToList();
        var filtered = responses.Where(r => r.Data.Contains("_3_")).ToList();
        filtered.Should().HaveCount(1);
    }

    [Fact]
    public void ApiResponse_String_Replace()
    {
        var responses = Enumerable.Range(1, 3).Select(i => ApiResponse<string>.Ok($"old_value_{i}")).ToList();
        var replaced = responses.Select(r => r.Data.Replace("old_value", "new_value")).ToList();
        replaced.All(r => r.StartsWith("new_value")).Should().BeTrue();
    }

    [Fact]
    public void ApiResponse_String_Split()
    {
        var response = ApiResponse<string>.Ok("Alice,Engineering,Senior");
        var parts = response.Data.Split(',');
        parts.Should().HaveCount(3);
        parts[0].Should().Be("Alice");
    }
}

public class PaginatedListAdvancedStringManipulationTests
{
    [Fact]
    public void PaginatedList_String_Trim()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "  SKU001  ", Name = "  Product A  ", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", UnitPrice = 20m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 2, 1, 10);
        result.Items[0].SKU.Should().Be("SKU001");
    }

    [Fact]
    public void PaginatedList_String_PadLeft()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = i.ToString().PadLeft(5, '0'), Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        result.Items[0].SKU.Should().Be("00001");
    }
}

public class ImportErrorAdvancedStringManipulationTests
{
    [Fact]
    public void ImportError_String_Format()
    {
        var error = new ImportError { RowNumber = 42, Column = "Email", Message = "Invalid" };
        var formatted = $"[{error.RowNumber:D4}] {error.Column}: {error.Message}";
        formatted.Should().Be("[0042] Email: Invalid");
    }
}

public class DashboardMetricAdvancedStringManipulationTests
{
    [Fact]
    public void DashboardMetric_String_ToUpper()
    {
        var metric = new DashboardMetricDto { Title = "revenue", Value = 100000m };
        metric.Title.ToUpper().Should().Be("REVENUE");
    }
}
