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

public class ApiResponseAdvancedAllAnyTests
{
    [Fact]
    public void All_ApiResponse_True()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.All(r => r.Data > 0).Should().BeTrue();
    }

    [Fact]
    public void All_ApiResponse_False()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.All(r => r.Data > 3).Should().BeFalse();
    }

    [Fact]
    public void Any_ApiResponse_True()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Any(r => r.Data == 3).Should().BeTrue();
    }

    [Fact]
    public void Any_ApiResponse_False()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Any(r => r.Data > 10).Should().BeFalse();
    }

    [Fact]
    public void Any_ApiResponse_Empty()
    {
        new List<ApiResponse<int>>().Any().Should().BeFalse();
    }
}

public class PaginatedListAdvancedAllAnyTests
{
    [Fact]
    public void All_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.All(p => p.UnitPrice > 0).Should().BeTrue();
    }

    [Fact]
    public void Any_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.Any(p => p.UnitPrice > 50m).Should().BeTrue();
    }
}

public class ImportErrorAdvancedAllAnyTests
{
    [Fact]
    public void All_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors.All(e => e.RowNumber > 0).Should().BeTrue();
    }

    [Fact]
    public void Any_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors.Any(e => e.RowNumber == 30).Should().BeTrue();
    }
}

public class DashboardMetricAdvancedAllAnyTests
{
    [Fact]
    public void All_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.All(m => m.Value > 0).Should().BeTrue();
    }

    [Fact]
    public void Any_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Any(m => m.Value > 3000m).Should().BeTrue();
    }
}
