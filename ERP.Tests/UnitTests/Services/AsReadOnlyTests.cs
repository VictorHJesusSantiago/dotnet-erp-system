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

public class ApiResponseAdvancedAsReadOnlyTests
{
    [Fact]
    public void AsReadOnly_ApiResponse()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        IReadOnlyList<ApiResponse<int>> readOnly = responses.AsReadOnly();
        readOnly.Count.Should().Be(5);
    }
}

public class PaginatedListAdvancedAsReadOnlyTests
{
    [Fact]
    public void AsReadOnly_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        IReadOnlyList<ProductListDto> readOnly = result.Items.AsReadOnly();
        readOnly.Count.Should().Be(10);
    }
}

public class ImportErrorAdvancedAsReadOnlyTests
{
    [Fact]
    public void AsReadOnly_ImportError()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        IReadOnlyList<ImportError> readOnly = errors.AsReadOnly();
        readOnly.Count.Should().Be(5);
    }
}

public class DashboardMetricAdvancedAsReadOnlyTests
{
    [Fact]
    public void AsReadOnly_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        IReadOnlyList<DashboardMetricDto> readOnly = metrics.AsReadOnly();
        readOnly.Count.Should().Be(5);
    }
}
