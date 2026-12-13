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

public class ApiResponseAdvancedMemoryTestsFromMemoryTests
{
    [Fact]
    public void ApiResponse_LargeCollection()
    {
        var responses = Enumerable.Range(1, 10000).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Should().HaveCount(10000);
        responses.Sum(r => r.Data).Should().Be(50005000);
    }
}

public class PaginatedListAdvancedMemoryTestsFromMemoryTests
{
    [Fact]
    public void PaginatedList_LargeCollection()
    {
        var items = Enumerable.Range(1, 10000).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D5}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10000, 1, 100);
        result.Items.Should().HaveCount(10000);
        result.TotalPages.Should().Be(100);
    }
}

public class ImportErrorAdvancedMemoryTests
{
    [Fact]
    public void ImportError_LargeCollection()
    {
        var errors = Enumerable.Range(1, 10000).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        errors.Should().HaveCount(10000);
    }
}

public class DashboardMetricAdvancedMemoryTests
{
    [Fact]
    public void DashboardMetric_LargeCollection()
    {
        var metrics = Enumerable.Range(1, 10000).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Should().HaveCount(10000);
    }
}
