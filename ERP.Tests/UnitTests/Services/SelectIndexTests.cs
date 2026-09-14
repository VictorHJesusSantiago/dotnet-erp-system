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

public class ApiResponseAdvancedSelectIndexTests
{
    [Fact]
    public void SelectIndex_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var projected = responses.Select((r, i) => new ApiResponse<string> { Data = $"Item {i}: {r.Data}" }).ToList();
        projected[0].Data.Should().Be("Item 0: 1");
        projected[4].Data.Should().Be("Item 4: 5");
    }
}

public class PaginatedListAdvancedSelectIndexTests
{
    [Fact]
    public void SelectIndex_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var indexed = result.Items.Select((p, i) => new { Index = i, p.Name }).ToList();
        indexed[0].Index.Should().Be(0);
        indexed[9].Index.Should().Be(9);
    }
}

public class ImportErrorAdvancedSelectIndexTests
{
    [Fact]
    public void SelectIndex_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var indexed = errors.Select((e, i) => new { Index = i, e.RowNumber }).ToList();
        indexed[0].Index.Should().Be(0);
        indexed[4].RowNumber.Should().Be(50);
    }
}

public class DashboardMetricAdvancedSelectIndexTests
{
    [Fact]
    public void SelectIndex_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var indexed = metrics.Select((m, i) => new { Index = i, m.Title }).ToList();
        indexed[2].Index.Should().Be(2);
        indexed[2].Title.Should().Be("Metric3");
    }
}
