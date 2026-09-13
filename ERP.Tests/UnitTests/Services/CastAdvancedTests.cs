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

public class ApiResponseAdvancedCastTests
{
    [Fact]
    public void Cast_ApiResponse()
    {
        var responses = new List<ApiResponse<object>>
        {
            ApiResponse<object>.Ok(1),
            ApiResponse<object>.Ok(2),
            ApiResponse<object>.Ok(3)
        };
        var casted = responses.Cast<ApiResponse<object>>().ToList();
        casted.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedCastTests
{
    [Fact]
    public void Cast_ProductListDto()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).Cast<ProductListDto>().ToList();
        items.Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedCastTests
{
    [Fact]
    public void Cast_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).Cast<ImportError>().ToList();
        errors.Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedCastTests
{
    [Fact]
    public void Cast_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).Cast<DashboardMetricDto>().ToList();
        metrics.Should().HaveCount(5);
    }
}
