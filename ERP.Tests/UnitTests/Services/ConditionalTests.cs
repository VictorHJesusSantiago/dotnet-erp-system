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

public class ApiResponseAdvancedConditionalTests
{
    [Fact]
    public void Where_ApiResponse_With_OrderBy()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var filtered = responses.Where(r => r.Data > 5).OrderByDescending(r => r.Data).ToList();
        filtered.Should().HaveCount(5);
        filtered[0].Data.Should().Be(10);
        filtered[4].Data.Should().Be(6);
    }

    [Fact]
    public void Where_ApiResponse_With_Select()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var projected = responses.Where(r => r.Data % 2 == 0).Select(r => r.Data * 10).ToList();
        projected.Should().HaveCount(2);
        projected.Should().Contain(new[] { 20, 40 });
    }

    [Fact]
    public void Where_ApiResponse_With_Take()
    {
        var responses = Enumerable.Range(1, 20).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var result = responses.Where(r => r.Data > 10).Take(3).ToList();
        result.Should().HaveCount(3);
        result[0].Data.Should().Be(11);
    }
}

public class PaginatedListAdvancedConditionalTests
{
    [Fact]
    public void Where_PaginatedList_With_OrderBy()
    {
        var items = Enumerable.Range(1, 20).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}",
            Category = i % 2 == 0 ? "Electronics" : "Clothing", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        var filtered = result.Items.Where(p => p.Category == "Electronics").OrderByDescending(p => p.UnitPrice).ToList();
        filtered.Should().HaveCount(10);
        filtered[0].UnitPrice.Should().Be(200m);
    }

    [Fact]
    public void Where_PaginatedList_With_Select()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var names = result.Items.Where(p => p.UnitPrice > 50m).Select(p => p.Name).ToList();
        names.Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedConditionalTests
{
    [Fact]
    public void Where_ImportError_With_GroupBy()
    {
        var errors = Enumerable.Range(1, 12).Select(i => new ImportError
        {
            RowNumber = i,
            Column = i % 3 == 0 ? "Email" : i % 3 == 1 ? "Phone" : "Amount",
            Message = $"Error {i}"
        }).ToList();
        var emailErrors = errors.Where(e => e.Column == "Email").ToList();
        emailErrors.Should().HaveCount(4);
    }
}

public class DashboardMetricAdvancedConditionalTests
{
    [Fact]
    public void Where_DashboardMetric_With_OrderBy()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var filtered = metrics.Where(m => m.Value > 5000m).OrderBy(m => m.Value).ToList();
        filtered.Should().HaveCount(5);
        filtered[0].Value.Should().Be(6000m);
    }
}
