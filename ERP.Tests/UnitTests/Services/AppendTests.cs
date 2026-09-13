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

public class ApiResponseAdvancedAppendTests
{
    [Fact]
    public void Append_ApiResponse()
    {
        var responses = Enumerable.Range(1, 3).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var appended = responses.Append(ApiResponse<int>.Ok(4)).ToList();
        appended.Should().HaveCount(4);
        appended[3].Data.Should().Be(4);
    }
}

public class PaginatedListAdvancedAppendTests
{
    [Fact]
    public void Append_PaginatedList()
    {
        var items = Enumerable.Range(1, 3).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var newItem = new ProductListDto { Id = Guid.NewGuid(), SKU = "SKU004", Name = "Product 4", UnitPrice = 40m };
        var appended = result.Items.Append(newItem).ToList();
        appended.Should().HaveCount(4);
        appended[3].SKU.Should().Be("SKU004");
    }
}

public class ImportErrorAdvancedAppendTests
{
    [Fact]
    public void Append_ImportError()
    {
        var errors = Enumerable.Range(1, 3).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var newError = new ImportError { RowNumber = 40, Message = "Error 4" };
        var appended = errors.Append(newError).ToList();
        appended.Should().HaveCount(4);
    }
}

public class DashboardMetricAdvancedAppendTests
{
    [Fact]
    public void Append_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var newMetric = new DashboardMetricDto { Title = "Metric4", Value = 4000m };
        var appended = metrics.Append(newMetric).ToList();
        appended.Should().HaveCount(4);
    }
}
