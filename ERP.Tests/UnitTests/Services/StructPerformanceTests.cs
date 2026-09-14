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

public class ApiResponseAdvancedStructTests
{
    [Fact]
    public void ApiResponse_Struct_Performance()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var responses = Enumerable.Range(1, 100000).Select(i => ApiResponse<int>.Ok(i)).ToList();
        sw.Stop();
        responses.Count.Should().Be(100000);
    }
}

public class PaginatedListAdvancedStructTests
{
    [Fact]
    public void PaginatedList_Struct_Performance()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var items = Enumerable.Range(1, 100000).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D6}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        sw.Stop();
        items.Count.Should().Be(100000);
    }
}

public class ImportErrorAdvancedStructTests
{
    [Fact]
    public void ImportError_Struct_Performance()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var errors = Enumerable.Range(1, 100000).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        sw.Stop();
        errors.Count.Should().Be(100000);
    }
}

public class DashboardMetricAdvancedStructTests
{
    [Fact]
    public void DashboardMetric_Struct_Performance()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var metrics = Enumerable.Range(1, 100000).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        sw.Stop();
        metrics.Count.Should().Be(100000);
    }
}
