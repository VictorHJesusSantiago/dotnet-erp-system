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

public class ApiResponseAdvancedLongCountTests
{
    [Fact]
    public void LongCount_ApiResponse()
    {
        var responses = Enumerable.Range(1, 100).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.LongCount().Should().Be(100);
    }

    [Fact]
    public void LongCount_ApiResponse_With_Predicate()
    {
        var responses = Enumerable.Range(1, 100).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.LongCount(r => r.Data > 50).Should().Be(50);
    }
}

public class PaginatedListAdvancedLongCountTests
{
    [Fact]
    public void LongCount_PaginatedList()
    {
        var items = Enumerable.Range(1, 100).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 100, 1, 10);
        result.Items.LongCount().Should().Be(100);
    }
}

public class ImportErrorAdvancedLongCountTests
{
    [Fact]
    public void LongCount_ImportError()
    {
        var errors = Enumerable.Range(1, 200).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        errors.LongCount().Should().Be(200);
    }
}

public class DashboardMetricAdvancedLongCountTests
{
    [Fact]
    public void LongCount_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 150).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.LongCount().Should().Be(150);
    }
}
