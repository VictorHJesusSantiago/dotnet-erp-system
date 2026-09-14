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

public class ApiResponseAdvancedUnionTests
{
    [Fact]
    public void Union_ApiResponse()
    {
        var first = Enumerable.Range(1, 3).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var second = Enumerable.Range(2, 3).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var union = first.Union(second).ToList();
        union.Should().HaveCount(4);
    }
}

public class PaginatedListAdvancedUnionTests
{
    [Fact]
    public void Union_PaginatedList()
    {
        var items1 = Enumerable.Range(1, 3).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(2, 3).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 3, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 3, 1, 10);
        var union = result1.Items.Union(result2.Items).ToList();
        union.Should().HaveCount(4);
    }
}

public class ImportErrorAdvancedUnionTests
{
    [Fact]
    public void Union_ImportError()
    {
        var first = Enumerable.Range(1, 3).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var second = Enumerable.Range(2, 3).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var union = first.Union(second).ToList();
        union.Should().HaveCount(4);
    }
}

public class DashboardMetricAdvancedUnionTests
{
    [Fact]
    public void Union_DashboardMetric()
    {
        var first = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var second = Enumerable.Range(2, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var union = first.Union(second).ToList();
        union.Should().HaveCount(4);
    }
}
