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

public class ApiResponseAdvancedSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_ApiResponse_True()
    {
        var first = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var second = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        first.SequenceEqual(second).Should().BeTrue();
    }

    [Fact]
    public void SequenceEqual_ApiResponse_False()
    {
        var first = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var second = Enumerable.Range(1, 4).Select(i => ApiResponse<int>.Ok(i)).ToList();
        first.SequenceEqual(second).Should().BeFalse();
    }
}

public class PaginatedListAdvancedSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_PaginatedList_True()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        result1.Items.SequenceEqual(result2.Items).Should().BeTrue();
    }
}

public class ImportErrorAdvancedSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_ImportError_False()
    {
        var first = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var second = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 20, Message = $"Error {i}" }).ToList();
        first.SequenceEqual(second).Should().BeFalse();
    }
}

public class DashboardMetricAdvancedSequenceEqualTests
{
    [Fact]
    public void SequenceEqual_DashboardMetric_False()
    {
        var first = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var second = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 2000m }).ToList();
        first.SequenceEqual(second).Should().BeFalse();
    }
}
