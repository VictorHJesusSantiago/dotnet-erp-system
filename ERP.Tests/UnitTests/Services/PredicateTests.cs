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

public class ApiResponseAdvancedPredicateTests
{
    [Fact]
    public void ApiResponse_Exists()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Exists(r => r.Data == 3).Should().BeTrue();
        responses.Exists(r => r.Data > 10).Should().BeFalse();
    }

    [Fact]
    public void ApiResponse_Find()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var found = responses.Find(r => r.Data == 3);
        found.Data.Should().Be(3);
    }

    [Fact]
    public void ApiResponse_FindAll()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var found = responses.FindAll(r => r.Data > 5);
        found.Should().HaveCount(5);
    }

    [Fact]
    public void ApiResponse_FindIndex()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var index = responses.FindIndex(r => r.Data == 3);
        index.Should().Be(2);
    }
}

public class PaginatedListAdvancedPredicateTests
{
    [Fact]
    public void PaginatedList_Exists()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.Any(p => p.UnitPrice == 50m).Should().BeTrue();
        result.Items.Any(p => p.UnitPrice == 1000m).Should().BeFalse();
    }
}

public class ImportErrorAdvancedPredicateTests
{
    [Fact]
    public void ImportError_Exists()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        errors.Any(e => e.RowNumber == 30).Should().BeTrue();
        errors.Any(e => e.RowNumber == 100).Should().BeFalse();
    }
}

public class DashboardMetricAdvancedPredicateTests
{
    [Fact]
    public void DashboardMetric_Exists()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Any(m => m.Value == 3000m).Should().BeTrue();
        metrics.Any(m => m.Value == 10000m).Should().BeFalse();
    }
}
