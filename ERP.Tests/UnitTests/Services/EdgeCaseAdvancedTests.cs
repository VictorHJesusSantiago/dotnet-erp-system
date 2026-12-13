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

public class ApiResponseAdvancedEdgeCaseTestsFromEdgeCaseAdvancedTests
{
    [Fact]
    public void ApiResponse_Single_Element()
    {
        var responses = new List<ApiResponse<int>> { ApiResponse<int>.Ok(42) };
        responses.Single().Data.Should().Be(42);
    }

    [Fact]
    public void ApiResponse_Large_Collection()
    {
        var responses = Enumerable.Range(1, 10000).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Should().HaveCount(10000);
        responses.Last().Data.Should().Be(10000);
    }

    [Fact]
    public void ApiResponse_Reverse_Empty()
    {
        var responses = new List<ApiResponse<int>>();
        var reversed = responses.Reverse().ToList();
        reversed.Should().BeEmpty();
    }
}

public class PaginatedListAdvancedEdgeCaseTestsFromEdgeCaseAdvancedTests
{
    [Fact]
    public void PaginatedList_Single_Page()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 100);
        result.TotalPages.Should().Be(1);
        result.Items.Should().HaveCount(5);
    }

    [Fact]
    public void PaginatedList_Exact_Page_Boundary()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 5);
        result.TotalPages.Should().Be(2);
    }

    [Fact]
    public void PaginatedList_Last_Page()
    {
        var items = Enumerable.Range(1, 25).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 25, 5, 5);
        result.Items.Should().HaveCount(5);
        result.Items[0].SKU.Should().Be("SKU021");
    }
}

public class ImportErrorAdvancedEdgeCaseTestsFromEdgeCaseAdvancedTests
{
    [Fact]
    public void ImportError_Single_Error()
    {
        var errors = new List<ImportError> { new() { RowNumber = 1, Message = "Only error" } };
        errors.Single().Message.Should().Be("Only error");
    }

    [Fact]
    public void ImportError_Large_Collection()
    {
        var errors = Enumerable.Range(1, 10000).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        errors.Should().HaveCount(10000);
    }
}

public class DashboardMetricAdvancedEdgeCaseTestsFromEdgeCaseAdvancedTests
{
    [Fact]
    public void DashboardMetric_Single_Metric()
    {
        var metrics = new List<DashboardMetricDto> { new() { Title = "Only", Value = 42m } };
        metrics.Single().Value.Should().Be(42m);
    }

    [Fact]
    public void DashboardMetric_Large_Collection()
    {
        var metrics = Enumerable.Range(1, 10000).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Should().HaveCount(10000);
    }
}
