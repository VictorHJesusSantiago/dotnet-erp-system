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

public class ApiResponseAdvancedFirstOrDefaultByTests
{
    [Fact]
    public void FirstOrDefaultBy_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var first = responses.FirstOrDefaultBy(r => r.Data > 3);
        first.Should().NotBeNull();
        first!.Data.Should().Be(4);
    }

    [Fact]
    public void FirstOrDefaultBy_ApiResponse_NotFound()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var first = responses.FirstOrDefaultBy(r => r.Data > 100);
        first.Should().BeNull();
    }
}

public class PaginatedListAdvancedFirstOrDefaultByTests
{
    [Fact]
    public void FirstOrDefaultBy_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var first = result.Items.FirstOrDefaultBy(p => p.UnitPrice > 50m);
        first.Should().NotBeNull();
        first!.SKU.Should().Be("SKU006");
    }
}

public class ImportErrorAdvancedFirstOrDefaultByTests
{
    [Fact]
    public void FirstOrDefaultBy_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Column = i % 2 == 0 ? "Email" : "Phone", Message = $"Error {i}" }).ToList();
        var first = errors.FirstOrDefaultBy(e => e.Column == "Email");
        first.Should().NotBeNull();
        first!.RowNumber.Should().Be(20);
    }
}

public class DashboardMetricAdvancedFirstOrDefaultByTests
{
    [Fact]
    public void FirstOrDefaultBy_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var first = metrics.FirstOrDefaultBy(m => m.Value > 3000m);
        first.Should().NotBeNull();
        first!.Title.Should().Be("Metric4");
    }
}
