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

public class ApiResponseAdvancedValidationTests
{
    [Fact]
    public void ApiResponse_Null_Check()
    {
        ApiResponse<int>? response = null;
        response.Should().BeNull();
    }

    [Fact]
    public void ApiResponse_Empty_Data()
    {
        var response = ApiResponse<string>.Ok(string.Empty);
        response.Data.Should().BeEmpty();
    }

    [Fact]
    public void ApiResponse_Default_Value()
    {
        var response = ApiResponse<int>.Ok(default);
        response.Data.Should().Be(0);
    }

    [Fact]
    public void ApiResponse_Max_Value()
    {
        var response = ApiResponse<int>.Ok(int.MaxValue);
        response.Data.Should().Be(int.MaxValue);
    }

    [Fact]
    public void ApiResponse_Min_Value()
    {
        var response = ApiResponse<int>.Ok(int.MinValue);
        response.Data.Should().Be(int.MinValue);
    }
}

public class PaginatedListAdvancedValidationTests
{
    [Fact]
    public void PaginatedList_Empty_Page()
    {
        var items = new List<ProductListDto>();
        var result = PaginatedList<ProductListDto>.Create(items, 0, 1, 10);
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void PaginatedList_Zero_PageSize()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 0);
        result.PageSize.Should().Be(0);
    }

    [Fact]
    public void PaginatedList_Negative_Page()
    {
        var items = new List<ProductListDto>();
        var result = PaginatedList<ProductListDto>.Create(items, 0, -1, 10);
        result.PageIndex.Should().Be(-1);
    }
}

public class ImportErrorAdvancedValidationTests
{
    [Fact]
    public void ImportError_Zero_RowNumber()
    {
        var error = new ImportError { RowNumber = 0, Message = "Zero row" };
        error.RowNumber.Should().Be(0);
    }

    [Fact]
    public void ImportError_Empty_Message()
    {
        var error = new ImportError { RowNumber = 1, Message = string.Empty };
        error.Message.Should().BeEmpty();
    }
}

public class DashboardMetricAdvancedValidationTests
{
    [Fact]
    public void DashboardMetric_Zero_Value()
    {
        var metric = new DashboardMetricDto { Title = "Zero", Value = 0m };
        metric.Value.Should().Be(0m);
    }

    [Fact]
    public void DashboardMetric_Negative_Value()
    {
        var metric = new DashboardMetricDto { Title = "Negative", Value = -1000m };
        metric.Value.Should().Be(-1000m);
    }
}
