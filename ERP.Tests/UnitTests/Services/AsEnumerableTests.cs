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

public class ApiResponseAdvancedAsEnumerableTests
{
    [Fact]
    public void AsEnumerable_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        IEnumerable<ApiResponse<int>> enumerable = responses.AsEnumerable();
        enumerable.Count().Should().Be(5);
    }
}

public class PaginatedListAdvancedAsEnumerableTests
{
    [Fact]
    public void AsEnumerable_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        IEnumerable<ProductListDto> enumerable = result.Items.AsEnumerable();
        enumerable.Count().Should().Be(10);
    }
}

public class ImportErrorAdvancedAsEnumerableTests
{
    [Fact]
    public void AsEnumerable_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        IEnumerable<ImportError> enumerable = errors.AsEnumerable();
        enumerable.Count().Should().Be(5);
    }
}

public class DashboardMetricAdvancedAsEnumerableTests
{
    [Fact]
    public void AsEnumerable_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        IEnumerable<DashboardMetricDto> enumerable = metrics.AsEnumerable();
        enumerable.Count().Should().Be(5);
    }
}
