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

public class ApiResponseAdvancedContainsTests
{
    [Fact]
    public void Contains_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Contains(ApiResponse<int>.Ok(3)).Should().BeTrue();
        responses.Contains(ApiResponse<int>.Ok(10)).Should().BeFalse();
    }
}

public class PaginatedListAdvancedContainsTests
{
    [Fact]
    public void Contains_PaginatedList()
    {
        var item = new ProductListDto { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", UnitPrice = 10m };
        var items = new List<ProductListDto> { item, new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", UnitPrice = 20m } };
        var result = PaginatedList<ProductListDto>.Create(items, 2, 1, 10);
        result.Items.Contains(item).Should().BeTrue();
    }
}

public class ImportErrorAdvancedContainsTests
{
    [Fact]
    public void Contains_ImportError()
    {
        var error = new ImportError { RowNumber = 30, Message = "Error 3" };
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors.Contains(error).Should().BeTrue();
    }
}

public class DashboardMetricAdvancedContainsTests
{
    [Fact]
    public void Contains_DashboardMetric()
    {
        var metric = new DashboardMetricDto { Title = "Metric3", Value = 3000m };
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Contains(metric).Should().BeTrue();
    }
}
