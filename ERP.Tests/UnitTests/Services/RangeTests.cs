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

public class ApiResponseAdvancedRangeTests
{
    [Fact]
    public void Range_ApiResponse()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i * 100)).ToList();
        responses.Should().HaveCount(10);
        responses[0].Data.Should().Be(100);
        responses[9].Data.Should().Be(1000);
    }

    [Fact]
    public void Range_ApiResponse_Empty()
    {
        var responses = Enumerable.Range(1, 0).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Should().BeEmpty();
    }
}

public class PaginatedListAdvancedRangeTests
{
    [Fact]
    public void Range_PaginatedList()
    {
        var items = Enumerable.Range(1, 50).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 50, 1, 10);
        result.TotalCount.Should().Be(50);
        result.TotalPages.Should().Be(5);
    }
}

public class ImportErrorAdvancedRangeTests
{
    [Fact]
    public void Range_ImportError()
    {
        var errors = Enumerable.Range(1, 100).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        errors.Should().HaveCount(100);
    }
}

public class DashboardMetricAdvancedRangeTests
{
    [Fact]
    public void Range_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 25).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Should().HaveCount(25);
    }
}
