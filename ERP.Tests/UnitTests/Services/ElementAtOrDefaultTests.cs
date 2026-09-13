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

public class ApiResponseAdvancedElementAtOrDefaultTests
{
    [Fact]
    public void ElementAt_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.ElementAt(2).Data.Should().Be(3);
    }

    [Fact]
    public void ElementAtOrDefault_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.ElementAtOrDefault(10).Should().BeNull();
    }
}

public class PaginatedListAdvancedElementAtOrDefaultTests
{
    [Fact]
    public void ElementAt_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.ElementAt(4).SKU.Should().Be("SKU005");
    }

    [Fact]
    public void ElementAtOrDefault_PaginatedList()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        result.Items.ElementAtOrDefault(10).Should().BeNull();
    }
}

public class ImportErrorAdvancedElementAtOrDefaultTests
{
    [Fact]
    public void ElementAt_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors.ElementAt(2).RowNumber.Should().Be(30);
    }

    [Fact]
    public void ElementAtOrDefault_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors.ElementAtOrDefault(10).Should().BeNull();
    }
}

public class DashboardMetricAdvancedElementAtOrDefaultTests
{
    [Fact]
    public void ElementAt_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.ElementAt(3).Title.Should().Be("Metric4");
    }

    [Fact]
    public void ElementAtOrDefault_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.ElementAtOrDefault(10).Should().BeNull();
    }
}
