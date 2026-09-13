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

public class ApiResponseAdvancedIndexingTests
{
    [Fact]
    public void ApiResponse_Index_Access()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses[0].Data.Should().Be(1);
        responses[4].Data.Should().Be(5);
    }

    [Fact]
    public void ApiResponse_Range_Access()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var slice = responses[2..5].ToList();
        slice.Should().HaveCount(3);
        slice[0].Data.Should().Be(3);
        slice[2].Data.Should().Be(5);
    }
}

public class PaginatedListAdvancedIndexingTests
{
    [Fact]
    public void PaginatedList_Index_Access()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items[0].SKU.Should().Be("SKU001");
        result.Items[9].SKU.Should().Be("SKU010");
    }

    [Fact]
    public void PaginatedList_Range_Access()
    {
        var items = Enumerable.Range(1, 20).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        var slice = result.Items[5..10].ToList();
        slice.Should().HaveCount(5);
        slice[0].SKU.Should().Be("SKU006");
    }
}

public class ImportErrorAdvancedIndexingTests
{
    [Fact]
    public void ImportError_Index_Access()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors[0].RowNumber.Should().Be(10);
        errors[4].RowNumber.Should().Be(50);
    }
}

public class DashboardMetricAdvancedIndexingTests
{
    [Fact]
    public void DashboardMetric_Index_Access()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics[0].Title.Should().Be("Metric1");
        metrics[4].Title.Should().Be("Metric5");
    }
}
