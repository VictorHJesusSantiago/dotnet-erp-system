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

public class ApiResponseAdvancedDistinctTests
{
    [Fact]
    public void Distinct_ApiResponse()
    {
        var responses = new List<ApiResponse<int>> { ApiResponse<int>.Ok(1), ApiResponse<int>.Ok(2), ApiResponse<int>.Ok(1), ApiResponse<int>.Ok(3) };
        var distinct = responses.Distinct().ToList();
        distinct.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedDistinctTests
{
    [Fact]
    public void Distinct_PaginatedList()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", UnitPrice = 20m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var distinct = result.Items.Distinct().ToList();
        distinct.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedDistinctTests
{
    [Fact]
    public void Distinct_ImportError()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 10, Message = "Error 1" },
            new() { RowNumber = 10, Message = "Error 1" },
            new() { RowNumber = 20, Message = "Error 2" }
        };
        var distinct = errors.Distinct().ToList();
        distinct.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedDistinctTests
{
    [Fact]
    public void Distinct_DashboardMetric()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m }
        };
        var distinct = metrics.Distinct().ToList();
        distinct.Should().HaveCount(2);
    }
}
