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

public class ApiResponseAdvancedParallelTests
{
    [Fact]
    public void ApiResponse_Parallel_Select()
    {
        var responses = Enumerable.Range(1, 1000).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var results = responses.AsParallel().Select(r => r.Data * 2).ToList();
        results.Should().HaveCount(1000);
        results.Should().Contain(2);
        results.Should().Contain(2000);
    }
}

public class PaginatedListAdvancedParallelTests
{
    [Fact]
    public void PaginatedList_Parallel_Select()
    {
        var items = Enumerable.Range(1, 1000).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D4}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 1000, 1, 100);
        var names = result.Items.AsParallel().Select(p => p.Name).ToList();
        names.Should().HaveCount(1000);
    }
}

public class ImportErrorAdvancedParallelTests
{
    [Fact]
    public void ImportError_Parallel_Select()
    {
        var errors = Enumerable.Range(1, 1000).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var messages = errors.AsParallel().Select(e => e.Message).ToList();
        messages.Should().HaveCount(1000);
    }
}

public class DashboardMetricAdvancedParallelTests
{
    [Fact]
    public void DashboardMetric_Parallel_Select()
    {
        var metrics = Enumerable.Range(1, 1000).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var values = metrics.AsParallel().Select(m => m.Value).ToList();
        values.Should().HaveCount(1000);
    }
}
