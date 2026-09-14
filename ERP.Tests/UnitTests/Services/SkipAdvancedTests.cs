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

public class ApiResponseAdvancedSkipTests
{
    [Fact]
    public void Skip_ApiResponse()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var skipped = responses.Skip(7).ToList();
        skipped.Should().HaveCount(3);
        skipped[0].Data.Should().Be(8);
    }

    [Fact]
    public void Skip_ApiResponse_MoreThanAvailable()
    {
        var responses = Enumerable.Range(1, 3).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var skipped = responses.Skip(10).ToList();
        skipped.Should().BeEmpty();
    }
}

public class PaginatedListAdvancedSkipTests
{
    [Fact]
    public void Skip_PaginatedList()
    {
        var items = Enumerable.Range(1, 100).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 100, 1, 10);
        var skipped = result.Items.Skip(95).ToList();
        skipped.Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedSkipTests
{
    [Fact]
    public void Skip_ImportError()
    {
        var errors = Enumerable.Range(1, 10).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var skipped = errors.Skip(5).ToList();
        skipped.Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedSkipTests
{
    [Fact]
    public void Skip_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 20).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var skipped = metrics.Skip(15).ToList();
        skipped.Should().HaveCount(5);
    }
}
