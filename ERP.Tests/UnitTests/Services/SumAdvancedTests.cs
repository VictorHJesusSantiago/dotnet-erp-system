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

public class ApiResponseAdvancedSumTests
{
    [Fact]
    public void Sum_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var sum = responses.Sum(r => r.Data);
        sum.Should().Be(15);
    }
}

public class PaginatedListAdvancedSumTests
{
    [Fact]
    public void Sum_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var sum = result.Items.Sum(p => p.UnitPrice);
        sum.Should().Be(550m);
    }
}

public class ImportErrorAdvancedSumTests
{
    [Fact]
    public void Sum_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var sum = errors.Sum(e => e.RowNumber);
        sum.Should().Be(150);
    }
}

public class DashboardMetricAdvancedSumTests
{
    [Fact]
    public void Sum_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var sum = metrics.Sum(m => m.Value);
        sum.Should().Be(15000m);
    }
}
