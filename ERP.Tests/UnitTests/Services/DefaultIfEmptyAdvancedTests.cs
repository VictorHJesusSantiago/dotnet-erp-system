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

public class ApiResponseAdvancedDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var result = responses.DefaultIfEmpty(ApiResponse<int>.Ok(0)).ToList();
        result.Should().HaveCount(5);
        result[0].Data.Should().Be(1);
    }

    [Fact]
    public void DefaultIfEmpty_ApiResponse_Empty()
    {
        var responses = new List<ApiResponse<int>>();
        var result = responses.DefaultIfEmpty(ApiResponse<int>.Ok(-1)).ToList();
        result.Should().HaveCount(1);
        result[0].Data.Should().Be(-1);
    }
}

public class PaginatedListAdvancedDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_PaginatedList()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var defaultItem = new ProductListDto { SKU = "DEFAULT", Name = "Default", UnitPrice = 0m };
        var itemsWithDefault = result.Items.DefaultIfEmpty(defaultItem).ToList();
        itemsWithDefault.Should().HaveCount(5);
        itemsWithDefault[0].SKU.Should().Be("SKU001");
    }
}

public class ImportErrorAdvancedDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_ImportError_Empty()
    {
        var errors = new List<ImportError>();
        var defaultError = new ImportError { RowNumber = 0, Message = "No errors" };
        var result = errors.DefaultIfEmpty(defaultError).ToList();
        result.Should().HaveCount(1);
        result[0].Message.Should().Be("No errors");
    }
}

public class DashboardMetricAdvancedDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_DashboardMetric_Empty()
    {
        var metrics = new List<DashboardMetricDto>();
        var defaultMetric = new DashboardMetricDto { Title = "Default", Value = 0m };
        var result = metrics.DefaultIfEmpty(defaultMetric).ToList();
        result.Should().HaveCount(1);
        result[0].Title.Should().Be("Default");
    }
}
