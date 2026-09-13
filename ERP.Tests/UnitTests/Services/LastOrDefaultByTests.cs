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

public class ApiResponseAdvancedLastOrDefaultByTests
{
    [Fact]
    public void LastOrDefaultBy_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var last = responses.LastOrDefaultBy(r => r.Data < 4);
        last.Should().NotBeNull();
        last!.Data.Should().Be(3);
    }

    [Fact]
    public void LastOrDefaultBy_ApiResponse_NotFound()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var last = responses.LastOrDefaultBy(r => r.Data > 100);
        last.Should().BeNull();
    }
}

public class PaginatedListAdvancedLastOrDefaultByTests
{
    [Fact]
    public void LastOrDefaultBy_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var last = result.Items.LastOrDefaultBy(p => p.UnitPrice < 50m);
        last.Should().NotBeNull();
        last!.SKU.Should().Be("SKU004");
    }
}

public class ImportErrorAdvancedLastOrDefaultByTests
{
    [Fact]
    public void LastOrDefaultBy_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Column = i % 2 == 0 ? "Email" : "Phone", Message = $"Error {i}" }).ToList();
        var last = errors.LastOrDefaultBy(e => e.Column == "Phone");
        last.Should().NotBeNull();
        last!.RowNumber.Should().Be(50);
    }
}

public class DashboardMetricAdvancedLastOrDefaultByTests
{
    [Fact]
    public void LastOrDefaultBy_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var last = metrics.LastOrDefaultBy(m => m.Value < 4000m);
        last.Should().NotBeNull();
        last!.Title.Should().Be("Metric3");
    }
}
