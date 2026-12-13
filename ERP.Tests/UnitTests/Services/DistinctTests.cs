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

public class ApiResponseAdvancedDistinctTestsFromDistinctTests
{
    [Fact]
    public void Distinct_ApiResponses_By_Data()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(1),
            ApiResponse<int>.Ok(2),
            ApiResponse<int>.Ok(1),
            ApiResponse<int>.Ok(3)
        };
        var distinct = responses.DistinctBy(r => r.Data).ToList();
        distinct.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedDistinctTestsFromDistinctTests
{
    [Fact]
    public void Distinct_PaginatedList_Items()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", UnitPrice = 20m },
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), SKU = "SKU003", Name = "Product C", UnitPrice = 30m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 4, 1, 10);
        var distinct = result.Items.DistinctBy(p => p.SKU).ToList();
        distinct.Should().HaveCount(3);
    }
}

public class ChartDataAdvancedDistinctTests
{
    [Fact]
    public void Distinct_ChartData_Labels()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q1", "Q3", "Q2" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 100000, 115000, 120000 } }
            }
        };
        var distinct = chart.Labels.Distinct().ToList();
        distinct.Should().HaveCount(3);
    }
}

public class ImportErrorAdvancedDistinctTestsFromDistinctTests
{
    [Fact]
    public void Distinct_ImportErrors_By_Column()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 1, Column = "Email", Message = "Invalid email" },
            new() { RowNumber = 2, Column = "Phone", Message = "Invalid phone" },
            new() { RowNumber = 3, Column = "Email", Message = "Required" },
            new() { RowNumber = 4, Column = "Amount", Message = "Must be positive" }
        };
        var distinct = errors.DistinctBy(e => e.Column).ToList();
        distinct.Should().HaveCount(3);
    }
}

public class DashboardMetricAdvancedDistinctTestsFromDistinctTests
{
    [Fact]
    public void Distinct_DashboardMetrics_By_Title()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Revenue", Value = 120000m },
            new() { Title = "Profit", Value = 20000m }
        };
        var distinct = metrics.DistinctBy(m => m.Title).ToList();
        distinct.Should().HaveCount(3);
    }
}
