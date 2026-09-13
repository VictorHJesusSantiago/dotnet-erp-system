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

public class ApiResponseAdvancedCompositionTests
{
    [Fact]
    public void ApiResponse_Chain_Methods()
    {
        var responses = Enumerable.Range(1, 20).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var result = responses
            .Where(r => r.Data % 2 == 0)
            .OrderByDescending(r => r.Data)
            .Take(5)
            .Select(r => r.Data * 10)
            .ToList();
        result.Should().HaveCount(5);
        result[0].Should().Be(40);
        result[4].Should().Be(30);
    }
}

public class PaginatedListAdvancedCompositionTests
{
    [Fact]
    public void PaginatedList_Chain_Methods()
    {
        var items = Enumerable.Range(1, 50).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            Category = i % 3 == 0 ? "A" : i % 3 == 1 ? "B" : "C",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 50, 1, 50);
        var filtered = result.Items
            .Where(p => p.Category == "A")
            .OrderByDescending(p => p.UnitPrice)
            .Take(3)
            .Select(p => p.Name)
            .ToList();
        filtered.Should().HaveCount(3);
        filtered[0].Should().Be("Product 48");
    }
}

public class ImportErrorAdvancedCompositionTests
{
    [Fact]
    public void ImportError_Chain_Methods()
    {
        var errors = Enumerable.Range(1, 30).Select(i => new ImportError
        {
            RowNumber = i,
            Column = i % 2 == 0 ? "Email" : "Phone",
            Message = $"Error {i}"
        }).ToList();
        var result = errors
            .Where(e => e.Column == "Email")
            .OrderBy(e => e.RowNumber)
            .Take(5)
            .Select(e => e.RowNumber)
            .ToList();
        result.Should().HaveCount(5);
        result[0].Should().Be(2);
    }
}

public class DashboardMetricAdvancedCompositionTests
{
    [Fact]
    public void DashboardMetric_Chain_Methods()
    {
        var metrics = Enumerable.Range(1, 20).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}",
            Value = i * 1000m,
            Color = i % 3 == 0 ? "green" : i % 3 == 1 ? "red" : "blue"
        }).ToList();
        var result = metrics
            .Where(m => m.Color == "green")
            .OrderByDescending(m => m.Value)
            .Take(3)
            .Select(m => m.Title)
            .ToList();
        result.Should().HaveCount(3);
        result[0].Should().Be("Metric18");
    }
}
