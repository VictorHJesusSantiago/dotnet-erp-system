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

public class ApiResponseAdvancedConversionTests
{
    [Fact]
    public void ApiResponse_Cast_Conversion()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<object>.Ok(i)).ToList();
        var casted = responses.Select(r => (int)r.Data).ToList();
        casted.Should().HaveCount(5);
        casted[0].Should().Be(1);
    }

    [Fact]
    public void ApiResponse_Convert_Conversion()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var converted = responses.Select(r => Convert.ToString(r.Data)).ToList();
        converted.Should().HaveCount(5);
        converted[0].Should().Be("1");
    }
}

public class PaginatedListAdvancedConversionTests
{
    [Fact]
    public void PaginatedList_Cast_Conversion()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var casted = result.Items.Cast<object>().ToList();
        casted.Should().HaveCount(5);
    }

    [Fact]
    public void PaginatedList_Convert_Conversion()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var converted = result.Items.Select(p => Convert.ToDecimal(p.UnitPrice)).ToList();
        converted.Should().HaveCount(5);
        converted[0].Should().Be(10m);
    }
}

public class ImportErrorAdvancedConversionTests
{
    [Fact]
    public void ImportError_Cast_Conversion()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var casted = errors.Cast<object>().ToList();
        casted.Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedConversionTests
{
    [Fact]
    public void DashboardMetric_Cast_Conversion()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var casted = metrics.Cast<object>().ToList();
        casted.Should().HaveCount(5);
    }
}
