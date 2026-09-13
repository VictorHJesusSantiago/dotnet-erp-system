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

public class ApiResponseAdvancedOptionalTests
{
    [Fact]
    public void ApiResponse_Optional_Pattern()
    {
        ApiResponse<int>? optional = ApiResponse<int>.Ok(42);
        optional.HasValue.Should().BeTrue();
        optional!.Value.Data.Should().Be(42);
    }

    [Fact]
    public void ApiResponse_Optional_Empty()
    {
        ApiResponse<int>? optional = null;
        optional.HasValue.Should().BeFalse();
    }
}

public class PaginatedListAdvancedOptionalTests
{
    [Fact]
    public void PaginatedList_Optional_Pattern()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        ProductListDto? first = result.Items.FirstOrDefault();
        first.Should().NotBeNull();
        first!.SKU.Should().Be("SKU001");
    }
}

public class ImportErrorAdvancedOptionalTests
{
    [Fact]
    public void ImportError_Optional_Pattern()
    {
        ImportError? optional = new ImportError { RowNumber = 10, Message = "Error" };
        optional.Should().NotBeNull();
        optional!.RowNumber.Should().Be(10);
    }
}

public class DashboardMetricAdvancedOptionalTests
{
    [Fact]
    public void DashboardMetric_Optional_Pattern()
    {
        DashboardMetricDto? optional = null;
        optional.Should().BeNull();
        var fallback = optional ?? new DashboardMetricDto { Title = "Default", Value = 0m };
        fallback.Title.Should().Be("Default");
    }
}
