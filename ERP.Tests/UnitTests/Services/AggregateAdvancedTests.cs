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

public class ApiResponseAdvancedAggregateTests
{
    [Fact]
    public void Aggregate_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var result = responses.Aggregate(0, (acc, r) => acc + r.Data);
        result.Should().Be(15);
    }

    [Fact]
    public void Aggregate_ApiResponse_Seedless()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var result = responses.Aggregate((acc, r) => acc + r.Data);
        result.Should().Be(15);
    }
}

public class PaginatedListAdvancedAggregateTests
{
    [Fact]
    public void Aggregate_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var agg = result.Items.Aggregate(0m, (acc, p) => acc + p.UnitPrice);
        agg.Should().Be(550m);
    }
}

public class ImportErrorAdvancedAggregateTests
{
    [Fact]
    public void Aggregate_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var agg = errors.Aggregate("", (acc, e) => acc + e.Message + ",");
        agg.Should().Be("Error 1,Error 2,Error 3,Error 4,Error 5,");
    }
}

public class DashboardMetricAdvancedAggregateTests
{
    [Fact]
    public void Aggregate_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var agg = metrics.Aggregate(0m, (acc, m) => acc + m.Value);
        agg.Should().Be(15000m);
    }
}
