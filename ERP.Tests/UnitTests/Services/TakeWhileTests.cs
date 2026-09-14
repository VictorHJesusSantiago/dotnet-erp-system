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

public class ApiResponseAdvancedTakeWhileTests
{
    [Fact]
    public void TakeWhile_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var taken = responses.TakeWhile(r => r.Data < 3).ToList();
        taken.Should().HaveCount(2);
        taken[0].Data.Should().Be(1);
        taken[1].Data.Should().Be(2);
    }

    [Fact]
    public void TakeWhile_ApiResponse_With_Index()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var taken = responses.TakeWhile((r, index) => index < 3).ToList();
        taken.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedTakeWhileTests
{
    [Fact]
    public void TakeWhile_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var taken = result.Items.TakeWhile(p => p.UnitPrice < 50m).ToList();
        taken.Should().HaveCount(4);
    }
}

public class ImportErrorAdvancedTakeWhileTests
{
    [Fact]
    public void TakeWhile_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var taken = errors.TakeWhile(e => e.RowNumber < 40).ToList();
        taken.Should().HaveCount(3);
    }
}

public class DashboardMetricAdvancedTakeWhileTests
{
    [Fact]
    public void TakeWhile_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var taken = metrics.TakeWhile(m => m.Value < 4000m).ToList();
        taken.Should().HaveCount(3);
    }
}
