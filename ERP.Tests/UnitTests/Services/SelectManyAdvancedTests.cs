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

public class ApiResponseAdvancedSelectManyTests
{
    [Fact]
    public void SelectMany_ApiResponse()
    {
        var responses = Enumerable.Range(1, 3).Select(i => ApiResponse<List<int>>.Ok(new List<int> { i, i * 10 })).ToList();
        var flattened = responses.SelectMany(r => r.Data).ToList();
        flattened.Should().HaveCount(6);
        flattened.Should().Contain(new[] { 1, 10, 2, 20, 3, 30 });
    }
}

public class PaginatedListAdvancedSelectManyTests
{
    [Fact]
    public void SelectMany_PaginatedList()
    {
        var items = Enumerable.Range(1, 3).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}",
            Tags = new List<string> { $"tag{i}a", $"tag{i}b" }, UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var flattened = result.Items.SelectMany(p => p.Tags ?? new List<string>()).ToList();
        flattened.Should().HaveCount(6);
    }
}

public class ImportErrorAdvancedSelectManyTests
{
    [Fact]
    public void SelectMany_ImportError()
    {
        var errors = Enumerable.Range(1, 3).Select(i => new ImportError
        {
            RowNumber = i, Message = $"Error {i}",
            AffectedRows = new List<int> { i, i + 10 }
        }).ToList();
        var flattened = errors.SelectMany(e => e.AffectedRows).ToList();
        flattened.Should().HaveCount(6);
    }
}

public class DashboardMetricAdvancedSelectManyTests
{
    [Fact]
    public void SelectMany_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}", Value = i * 1000m,
            Labels = new List<string> { $"label{i}a", $"label{i}b" }
        }).ToList();
        var flattened = metrics.SelectMany(m => m.Labels ?? new List<string>()).ToList();
        flattened.Should().HaveCount(6);
    }
}
