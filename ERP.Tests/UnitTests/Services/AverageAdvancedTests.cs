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

public class ApiResponseAdvancedAverageTests
{
    [Fact]
    public void Average_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var avg = responses.Average(r => r.Data);
        avg.Should().Be(3);
    }
}

public class PaginatedListAdvancedAverageTests
{
    [Fact]
    public void Average_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var avg = result.Items.Average(p => p.UnitPrice);
        avg.Should().Be(55m);
    }
}

public class ImportErrorAdvancedAverageTests
{
    [Fact]
    public void Average_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var avg = errors.Average(e => e.RowNumber);
        avg.Should().Be(30);
    }
}

public class DashboardMetricAdvancedAverageTests
{
    [Fact]
    public void Average_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var avg = metrics.Average(m => m.Value);
        avg.Should().Be(3000m);
    }
}
