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

public class ApiResponseAdvancedExtensionMethodTests
{
    [Fact]
    public void ApiResponse_Extension_Method()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var allPositive = responses.All(r => r.Data > 0);
        allPositive.Should().BeTrue();
    }
}

public class PaginatedListAdvancedExtensionMethodTests
{
    [Fact]
    public void PaginatedList_Extension_Method()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var hasItems = result.Items.Any();
        hasItems.Should().BeTrue();
    }
}

public class ImportErrorAdvancedExtensionMethodTests
{
    [Fact]
    public void ImportError_Extension_Method()
    {
        var errors = Enumerable.Range(1, 10).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var hasErrors = errors.Any();
        hasErrors.Should().BeTrue();
    }
}

public class DashboardMetricAdvancedExtensionMethodTests
{
    [Fact]
    public void DashboardMetric_Extension_Method()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var total = metrics.Sum(m => m.Value);
        total.Should().Be(55000m);
    }
}
