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

public class ApiResponseAdvancedSkipWhileTests
{
    [Fact]
    public void SkipWhile_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var skipped = responses.SkipWhile(r => r.Data < 3).ToList();
        skipped.Should().HaveCount(3);
        skipped[0].Data.Should().Be(3);
    }

    [Fact]
    public void SkipWhile_ApiResponse_With_Index()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var skipped = responses.SkipWhile((r, index) => index < 2).ToList();
        skipped.Should().HaveCount(3);
        skipped[0].Data.Should().Be(3);
    }
}

public class PaginatedListAdvancedSkipWhileTests
{
    [Fact]
    public void SkipWhile_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var skipped = result.Items.SkipWhile(p => p.UnitPrice < 50m).ToList();
        skipped.Should().HaveCount(6);
    }
}

public class ImportErrorAdvancedSkipWhileTests
{
    [Fact]
    public void SkipWhile_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var skipped = errors.SkipWhile(e => e.RowNumber < 40).ToList();
        skipped.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedSkipWhileTests
{
    [Fact]
    public void SkipWhile_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var skipped = metrics.SkipWhile(m => m.Value < 4000m).ToList();
        skipped.Should().HaveCount(2);
    }
}
