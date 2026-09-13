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

public class ApiResponseAdvancedIntersectTests
{
    [Fact]
    public void Intersect_ApiResponse()
    {
        var first = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var second = Enumerable.Range(3, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var intersect = first.Intersect(second).ToList();
        intersect.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedIntersectTests
{
    [Fact]
    public void Intersect_PaginatedList()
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
        var intersect = result1.Items.Intersect(result2.Items).ToList();
        intersect.Should().HaveCount(3);
    }
}

public class ImportErrorAdvancedIntersectTests
{
    [Fact]
    public void Intersect_ImportError()
    {
        var first = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var second = Enumerable.Range(3, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var intersect = first.Intersect(second).ToList();
        intersect.Should().HaveCount(3);
    }
}

public class DashboardMetricAdvancedIntersectTests
{
    [Fact]
    public void Intersect_DashboardMetric()
    {
        var first = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var second = Enumerable.Range(3, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var intersect = first.Intersect(second).ToList();
        intersect.Should().HaveCount(3);
    }
}
