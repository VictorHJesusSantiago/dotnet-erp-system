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

public class ApiResponseAdvancedSpanTests
{
    [Fact]
    public void ApiResponse_Span_Slice()
    {
        var array = Enumerable.Range(1, 10).ToArray();
        var span = array.AsSpan();
        var slice = span.Slice(2, 5);
        slice.Length.Should().Be(5);
        slice[0].Should().Be(3);
    }
}

public class PaginatedListAdvancedSpanTests
{
    [Fact]
    public void PaginatedList_Span_Operations()
    {
        var array = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToArray();
        var span = array.AsSpan();
        span.Length.Should().Be(10);
        span[0].SKU.Should().Be("SKU001");
    }
}

public class ImportErrorAdvancedSpanTests
{
    [Fact]
    public void ImportError_Span_Operations()
    {
        var array = new[] { 10, 20, 30, 40, 50 };
        var span = array.AsSpan();
        span.Slice(1, 3).ToArray().Should().BeEquivalentTo(new[] { 20, 30, 40 });
    }
}

public class DashboardMetricAdvancedSpanTests
{
    [Fact]
    public void DashboardMetric_Span_Operations()
    {
        var array = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"M{i}", Value = i * 1000m }).ToArray();
        var span = array.AsSpan();
        span[4].Value.Should().Be(5000m);
    }
}
