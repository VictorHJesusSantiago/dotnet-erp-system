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

public class ApiResponseAdvancedUnionByTests
{
    [Fact]
    public void UnionBy_ApiResponse()
    {
        var first = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var second = Enumerable.Range(3, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var union = first.UnionBy(second, r => r.Data).ToList();
        union.Should().HaveCount(7);
    }
}

public class PaginatedListAdvancedUnionByTests
{
    [Fact]
    public void UnionBy_PaginatedList()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(3, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        var union = result1.Items.UnionBy(result2.Items, p => p.SKU).ToList();
        union.Should().HaveCount(7);
    }
}

public class ImportErrorAdvancedUnionByTests
{
    [Fact]
    public void UnionBy_ImportError()
    {
        var first = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var second = Enumerable.Range(3, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var union = first.UnionBy(second, e => e.RowNumber).ToList();
        union.Should().HaveCount(7);
    }
}

public class DashboardMetricAdvancedUnionByTests
{
    [Fact]
    public void UnionBy_DashboardMetric()
    {
        var first = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var second = Enumerable.Range(3, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var union = first.UnionBy(second, m => m.Title).ToList();
        union.Should().HaveCount(7);
    }
}
