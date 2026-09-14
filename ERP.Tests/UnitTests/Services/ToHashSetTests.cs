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

public class ApiResponseAdvancedToHashSetTests
{
    [Fact]
    public void ToHashSet_ApiResponse()
    {
        var responses = new List<ApiResponse<int>> { ApiResponse<int>.Ok(1), ApiResponse<int>.Ok(2), ApiResponse<int>.Ok(1) };
        var set = responses.Select(r => r.Data).ToHashSet();
        set.Should().HaveCount(2);
        set.Should().Contain(1);
        set.Should().Contain(2);
    }
}

public class PaginatedListAdvancedToHashSetTests
{
    [Fact]
    public void ToHashSet_PaginatedList()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", Category = "Electronics", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", Category = "Electronics", UnitPrice = 20m },
            new() { Id = Guid.NewGuid(), SKU = "SKU003", Name = "Product C", Category = "Clothing", UnitPrice = 30m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        var set = result.Items.Select(p => p.Category).ToHashSet();
        set.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedToHashSetTests
{
    [Fact]
    public void ToHashSet_ImportError()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 10, Column = "Email", Message = "Error 1" },
            new() { RowNumber = 20, Column = "Email", Message = "Error 2" },
            new() { RowNumber = 30, Column = "Phone", Message = "Error 3" }
        };
        var set = errors.Select(e => e.Column).ToHashSet();
        set.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedToHashSetTests
{
    [Fact]
    public void ToHashSet_DashboardMetric()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m, Color = "green" },
            new() { Title = "Expenses", Value = 80000m, Color = "red" },
            new() { Title = "Profit", Value = 20000m, Color = "green" }
        };
        var set = metrics.Select(m => m.Color).ToHashSet();
        set.Should().HaveCount(2);
    }
}
