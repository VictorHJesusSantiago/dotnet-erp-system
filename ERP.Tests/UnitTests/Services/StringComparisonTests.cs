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

public class ApiResponseAdvancedStringComparisonTests
{
    [Fact]
    public void ApiResponse_CaseInsensitiveComparison()
    {
        var responses = new List<ApiResponse<string>>
        {
            ApiResponse<string>.Ok("Alice"),
            ApiResponse<string>.Ok("BOB"),
            ApiResponse<string>.Ok("charlie")
        };
        var found = responses.First(r => string.Equals(r.Data, "bob", StringComparison.OrdinalIgnoreCase));
        found.Data.Should().Be("BOB");
    }

    [Fact]
    public void ApiResponse_ContainsSubstring()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<string>.Ok($"Employee_{i:D3}")).ToList();
        var filtered = responses.Where(r => r.Data.Contains("_3")).ToList();
        filtered.Should().HaveCount(1);
        filtered[0].Data.Should().Be("Employee_003");
    }

    [Fact]
    public void ApiResponse_StartsWith()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<string>.Ok($"EMP{i:D3}")).ToList();
        var filtered = responses.Where(r => r.Data.StartsWith("EMP00")).ToList();
        filtered.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedStringComparisonTests
{
    [Fact]
    public void PaginatedList_CaseInsensitive()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "sku001", Name = "Product A", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", UnitPrice = 20m },
            new() { Id = Guid.NewGuid(), SKU = "Sku003", Name = "Product C", UnitPrice = 30m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var filtered = result.Items.Where(p => p.SKU.StartsWith("sku", StringComparison.OrdinalIgnoreCase)).ToList();
        filtered.Should().HaveCount(3);
    }
}

public class ImportErrorAdvancedStringComparisonTests
{
    [Fact]
    public void ImportError_CaseInsensitive()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 10, Column = "email", Message = "invalid" },
            new() { RowNumber = 20, Column = "EMAIL", Message = "empty" }
        };
        var filtered = errors.Where(e => string.Equals(e.Column, "email", StringComparison.OrdinalIgnoreCase)).ToList();
        filtered.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedStringComparisonTests
{
    [Fact]
    public void DashboardMetric_CaseInsensitive()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m, Color = "GREEN" },
            new() { Title = "Expenses", Value = 80000m, Color = "red" }
        };
        var filtered = metrics.Where(m => string.Equals(m.Color, "green", StringComparison.OrdinalIgnoreCase)).ToList();
        filtered.Should().HaveCount(1);
    }
}
