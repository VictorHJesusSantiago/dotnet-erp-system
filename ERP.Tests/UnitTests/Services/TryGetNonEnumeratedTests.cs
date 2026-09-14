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

public class ApiResponseAdvancedTryGetNonEnumeratedTests
{
    [Fact]
    public void TryGetNonEnumerated_List()
    {
        var responses = new List<ApiResponse<int>> { ApiResponse<int>.Ok(1), ApiResponse<int>.Ok(2) };
        var result = responses.TryGetNonEnumeratedCount(out var count);
        result.Should().BeTrue();
        count.Should().Be(2);
    }

    [Fact]
    public void TryGetNonEnumerated_Enumerable()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i));
        var result = responses.TryGetNonEnumeratedCount(out var count);
        result.Should().BeFalse();
    }
}

public class PaginatedListAdvancedTryGetNonEnumeratedTests
{
    [Fact]
    public void TryGetNonEnumerated_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var gotCount = result.Items.TryGetNonEnumeratedCount(out var count);
        gotCount.Should().BeTrue();
        count.Should().Be(10);
    }
}

public class ImportErrorAdvancedTryGetNonEnumeratedTests
{
    [Fact]
    public void TryGetNonEnumerated_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var gotCount = errors.TryGetNonEnumeratedCount(out var count);
        gotCount.Should().BeTrue();
        count.Should().Be(5);
    }
}

public class DashboardMetricAdvancedTryGetNonEnumeratedTests
{
    [Fact]
    public void TryGetNonEnumerated_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var gotCount = metrics.TryGetNonEnumeratedCount(out var count);
        gotCount.Should().BeTrue();
        count.Should().Be(5);
    }
}
