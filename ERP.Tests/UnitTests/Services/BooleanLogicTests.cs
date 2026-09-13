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

public class ApiResponseAdvancedBooleanLogicTests
{
    [Fact]
    public void ApiResponse_And_Logic()
    {
        var responses = Enumerable.Range(1, 20).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var filtered = responses.Where(r => r.Data > 5 && r.Data < 15).ToList();
        filtered.Should().HaveCount(9);
    }

    [Fact]
    public void ApiResponse_Or_Logic()
    {
        var responses = Enumerable.Range(1, 20).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var filtered = responses.Where(r => r.Data <= 3 || r.Data >= 18).ToList();
        filtered.Should().HaveCount(6);
    }

    [Fact]
    public void ApiResponse_Not_Logic()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var filtered = responses.Where(r => !(r.Data % 2 == 0)).ToList();
        filtered.Should().HaveCount(5);
    }
}

public class PaginatedListAdvancedBooleanLogicTests
{
    [Fact]
    public void PaginatedList_Combined_Filters()
    {
        var items = Enumerable.Range(1, 50).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            Category = i % 2 == 0 ? "Electronics" : "Clothing",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 50, 1, 50);
        var filtered = result.Items.Where(p => p.Category == "Electronics" && p.UnitPrice > 100m).ToList();
        filtered.Should().HaveCount(20);
    }
}

public class ImportErrorAdvancedBooleanLogicTests
{
    [Fact]
    public void ImportError_Combined_Filters()
    {
        var errors = Enumerable.Range(1, 30).Select(i => new ImportError
        {
            RowNumber = i,
            Column = i % 3 == 0 ? "Email" : i % 3 == 1 ? "Phone" : "Amount",
            Message = $"Error {i}"
        }).ToList();
        var filtered = errors.Where(e => e.Column == "Email" || e.Column == "Phone").ToList();
        filtered.Should().HaveCount(20);
    }
}

public class DashboardMetricAdvancedBooleanLogicTests
{
    [Fact]
    public void DashboardMetric_Combined_Filters()
    {
        var metrics = Enumerable.Range(1, 30).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}",
            Value = i * 1000m,
            Color = i % 3 == 0 ? "green" : i % 3 == 1 ? "red" : "blue"
        }).ToList();
        var filtered = metrics.Where(m => m.Value > 10000m && m.Color != "red").ToList();
        filtered.Should().HaveCount(10);
    }
}
