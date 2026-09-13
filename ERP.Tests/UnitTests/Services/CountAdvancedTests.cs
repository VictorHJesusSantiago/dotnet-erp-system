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

public class ApiResponseAdvancedCountTests
{
    [Fact]
    public void Count_ApiResponse()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Count().Should().Be(10);
    }

    [Fact]
    public void Count_ApiResponse_With_Predicate()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Count(r => r.Data > 5).Should().Be(5);
    }
}

public class PaginatedListAdvancedCountTests
{
    [Fact]
    public void Count_PaginatedList()
    {
        var items = Enumerable.Range(1, 20).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        result.Items.Count().Should().Be(20);
    }
}

public class ImportErrorAdvancedCountTests
{
    [Fact]
    public void Count_ImportError()
    {
        var errors = Enumerable.Range(1, 15).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        errors.Count().Should().Be(15);
    }
}

public class DashboardMetricAdvancedCountTests
{
    [Fact]
    public void Count_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 25).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Count().Should().Be(25);
    }
}
