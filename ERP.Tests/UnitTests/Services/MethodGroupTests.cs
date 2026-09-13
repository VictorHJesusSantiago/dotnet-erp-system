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

public class ApiResponseAdvancedMethodGroupTests
{
    [Fact]
    public void ApiResponse_Method_Group()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var doubled = responses.Select(DoubleValue).ToList();
        doubled.Should().BeEquivalentTo(new[] { 2, 4, 6, 8, 10 });
    }

    private static int DoubleValue(ApiResponse<int> r) => r.Data * 2;

    [Fact]
    public void ApiResponse_Method_Group_Filter()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var evens = responses.Where(IsEven).ToList();
        evens.Should().HaveCount(5);
    }

    private static bool IsEven(ApiResponse<int> r) => r.Data % 2 == 0;
}

public class PaginatedListAdvancedMethodGroupTests
{
    [Fact]
    public void PaginatedList_Method_Group()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var names = result.Items.Select(GetName).ToList();
        names[0].Should().Be("Product 1");
    }

    private static string GetName(ProductListDto p) => p.Name;
}

public class ImportErrorAdvancedMethodGroupTests
{
    [Fact]
    public void ImportError_Method_Group()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var rows = errors.Select(GetRow).ToList();
        rows.Should().BeEquivalentTo(new[] { 10, 20, 30, 40, 50 });
    }

    private static int GetRow(ImportError e) => e.RowNumber;
}

public class DashboardMetricAdvancedMethodGroupTests
{
    [Fact]
    public void DashboardMetric_Method_Group()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var titles = metrics.Select(GetTitle).ToList();
        titles.Should().BeEquivalentTo(new[] { "Metric1", "Metric2", "Metric3", "Metric4", "Metric5" });
    }

    private static string GetTitle(DashboardMetricDto m) => m.Title;
}
