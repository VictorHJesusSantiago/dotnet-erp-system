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

public class ApiResponseAdvancedTakeTests
{
    [Fact]
    public void Take_ApiResponse()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var taken = responses.Take(3).ToList();
        taken.Should().HaveCount(3);
        taken[2].Data.Should().Be(3);
    }

    [Fact]
    public void Take_ApiResponse_MoreThanAvailable()
    {
        var responses = Enumerable.Range(1, 3).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var taken = responses.Take(10).ToList();
        taken.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedTakeTests
{
    [Fact]
    public void Take_PaginatedList()
    {
        var items = Enumerable.Range(1, 100).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 100, 1, 10);
        var taken = result.Items.Take(5).ToList();
        taken.Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedTakeTests
{
    [Fact]
    public void Take_ImportError()
    {
        var errors = Enumerable.Range(1, 10).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var taken = errors.Take(5).ToList();
        taken.Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedTakeTests
{
    [Fact]
    public void Take_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 20).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var taken = metrics.Take(7).ToList();
        taken.Should().HaveCount(7);
    }
}
