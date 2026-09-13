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

public class ApiResponseAdvancedFirstLastTests
{
    [Fact]
    public void First_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.First().Data.Should().Be(1);
    }

    [Fact]
    public void First_ApiResponse_With_Predicate()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.First(r => r.Data > 3).Data.Should().Be(4);
    }

    [Fact]
    public void FirstOrDefault_ApiResponse()
    {
        var responses = new List<ApiResponse<int>>();
        responses.FirstOrDefault().Should().BeNull();
    }

    [Fact]
    public void Last_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Last().Data.Should().Be(5);
    }

    [Fact]
    public void LastOrDefault_ApiResponse()
    {
        var responses = new List<ApiResponse<int>>();
        responses.LastOrDefault().Should().BeNull();
    }
}

public class PaginatedListAdvancedFirstLastTests
{
    [Fact]
    public void First_PaginatedList()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        result.Items.First().SKU.Should().Be("SKU001");
    }

    [Fact]
    public void Last_PaginatedList()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        result.Items.Last().SKU.Should().Be("SKU005");
    }
}

public class ImportErrorAdvancedFirstLastTests
{
    [Fact]
    public void First_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors.First().RowNumber.Should().Be(10);
    }

    [Fact]
    public void Last_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors.Last().RowNumber.Should().Be(50);
    }
}

public class DashboardMetricAdvancedFirstLastTests
{
    [Fact]
    public void First_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.First().Title.Should().Be("Metric1");
    }

    [Fact]
    public void Last_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Last().Title.Should().Be("Metric5");
    }
}
