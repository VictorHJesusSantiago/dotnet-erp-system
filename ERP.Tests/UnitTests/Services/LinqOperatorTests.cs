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

public class ApiResponseAdvancedLinqOperatorTests
{
    [Fact]
    public void ApiResponse_DistinctCount()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(1), ApiResponse<int>.Ok(2), ApiResponse<int>.Ok(1),
            ApiResponse<int>.Ok(3), ApiResponse<int>.Ok(2)
        };
        responses.DistinctBy(r => r.Data).Count().Should().Be(3);
    }

    [Fact]
    public void ApiResponse_ZipWithIndex()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var indexed = responses.Zip(Enumerable.Range(1, 5)).ToList();
        indexed.Should().HaveCount(5);
        indexed[0].First.Data.Should().Be(1);
        indexed[0].Second.Should().Be(1);
    }
}

public class PaginatedListAdvancedLinqOperatorTests
{
    [Fact]
    public void PaginatedList_DistinctCount()
    {
        var items = new List<ProductListDto>
        {
            new() { SKU = "SKU001", Name = "P1", Category = "A", UnitPrice = 10m },
            new() { SKU = "SKU002", Name = "P2", Category = "A", UnitPrice = 20m },
            new() { SKU = "SKU003", Name = "P3", Category = "B", UnitPrice = 30m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 3, 1, 10);
        result.Items.DistinctBy(p => p.Category).Count().Should().Be(2);
    }
}

public class ImportErrorAdvancedLinqOperatorTests
{
    [Fact]
    public void ImportError_DistinctCount()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 10, Column = "Email" },
            new() { RowNumber = 20, Column = "Phone" },
            new() { RowNumber = 30, Column = "Email" }
        };
        errors.DistinctBy(e => e.Column).Count().Should().Be(2);
    }
}

public class DashboardMetricAdvancedLinqOperatorTests
{
    [Fact]
    public void DashboardMetric_DistinctCount()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "M1", Value = 1000m, Color = "red" },
            new() { Title = "M2", Value = 2000m, Color = "blue" },
            new() { Title = "M3", Value = 3000m, Color = "red" }
        };
        metrics.DistinctBy(m => m.Color).Count().Should().Be(2);
    }
}
