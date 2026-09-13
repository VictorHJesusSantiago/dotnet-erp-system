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

public class ApiResponseAdvancedPrependTests
{
    [Fact]
    public void Prepend_ApiResponse()
    {
        var responses = Enumerable.Range(2, 3).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var prepended = responses.Prepend(ApiResponse<int>.Ok(1)).ToList();
        prepended.Should().HaveCount(4);
        prepended[0].Data.Should().Be(1);
    }
}

public class PaginatedListAdvancedPrependTests
{
    [Fact]
    public void Prepend_PaginatedList()
    {
        var items = Enumerable.Range(2, 3).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var firstItem = new ProductListDto { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product 1", UnitPrice = 10m };
        var prepended = result.Items.Prepend(firstItem).ToList();
        prepended.Should().HaveCount(4);
        prepended[0].SKU.Should().Be("SKU001");
    }
}

public class ImportErrorAdvancedPrependTests
{
    [Fact]
    public void Prepend_ImportError()
    {
        var errors = Enumerable.Range(2, 3).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var newError = new ImportError { RowNumber = 10, Message = "Error 1" };
        var prepended = errors.Prepend(newError).ToList();
        prepended.Should().HaveCount(4);
        prepended[0].RowNumber.Should().Be(10);
    }
}

public class DashboardMetricAdvancedPrependTests
{
    [Fact]
    public void Prepend_DashboardMetric()
    {
        var metrics = Enumerable.Range(2, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var newMetric = new DashboardMetricDto { Title = "Metric1", Value = 1000m };
        var prepended = metrics.Prepend(newMetric).ToList();
        prepended.Should().HaveCount(4);
        prepended[0].Title.Should().Be("Metric1");
    }
}
