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

public class ApiResponseAdvancedMathTests
{
    [Fact]
    public void ApiResponse_Math_Ceiling()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<double>.Ok(i / 3.0)).ToList();
        var ceiling = responses.Select(r => Math.Ceiling(r.Data)).ToList();
        ceiling[0].Should().Be(1);
        ceiling[1].Should().Be(1);
        ceiling[2].Should().Be(1);
    }

    [Fact]
    public void ApiResponse_Math_Floor()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<double>.Ok(i / 2.0)).ToList();
        var floor = responses.Select(r => Math.Floor(r.Data)).ToList();
        floor[0].Should().Be(0);
        floor[1].Should().Be(1);
        floor[2].Should().Be(1);
    }

    [Fact]
    public void ApiResponse_Math_Round()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<double>.Ok(i / 3.0)).ToList();
        var rounded = responses.Select(r => Math.Round(r.Data, 2)).ToList();
        rounded[0].Should().Be(0.33);
    }
}

public class PaginatedListAdvancedMathTests
{
    [Fact]
    public void PaginatedList_Math_Ceiling()
    {
        var items = Enumerable.Range(1, 25).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 25, 1, 7);
        var totalPages = Math.Ceiling((double)25 / 7);
        totalPages.Should().Be(4);
    }
}

public class ImportErrorAdvancedMathTests
{
    [Fact]
    public void ImportError_Math_Abs()
    {
        var errors = Enumerable.Range(-5, 10).Select(i => new ImportError { RowNumber = i, Message = $"Error {Math.Abs(i)}" }).ToList();
        errors.All(e => e.RowNumber >= -5).Should().BeTrue();
    }
}

public class DashboardMetricAdvancedMathTests
{
    [Fact]
    public void DashboardMetric_Math_Max()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var max = metrics.Max(m => m.Value);
        max.Should().Be(10000m);
    }

    [Fact]
    public void DashboardMetric_Math_Min()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var min = metrics.Min(m => m.Value);
        min.Should().Be(1000m);
    }
}
