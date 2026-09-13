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

public class ApiResponseAdvancedFilteringTests
{
    [Fact]
    public void Filter_ApiResponses_By_Success()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(1),
            ApiResponse.Fail("Error"),
            ApiResponse<int>.Ok(3)
        };
        var successful = responses.Where(r => r.Success).ToList();
        successful.Should().HaveCount(2);
    }

    [Fact]
    public void Filter_ApiResponses_By_Data_Value()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(10),
            ApiResponse<int>.Ok(20),
            ApiResponse<int>.Ok(30)
        };
        var filtered = responses.Where(r => r.Data > 15).ToList();
        filtered.Should().HaveCount(2);
    }
}

public class PaginatedListAdvancedFilteringTests
{
    [Fact]
    public void Filter_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 20).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m,
            TotalStock = i * 100
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        var expensiveProducts = result.Items.Where(p => p.UnitPrice > 100).ToList();
        expensiveProducts.Should().HaveCount(9);
    }
}

public class ChartDataAdvancedFilteringTests
{
    [Fact]
    public void Filter_ChartData_By_Label()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } },
                new() { Label = "Expenses", Data = new List<decimal> { 80000, 90000, 85000, 100000 } }
            }
        };
        var revenueDataset = chart.Datasets.Where(d => d.Label == "Revenue").ToList();
        revenueDataset.Should().HaveCount(1);
    }
}

public class ImportErrorAdvancedFilteringTests
{
    [Fact]
    public void Filter_ImportErrors_By_Column()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 1, Column = "Email", Message = "Invalid email" },
            new() { RowNumber = 2, Column = "Phone", Message = "Invalid phone" },
            new() { RowNumber = 3, Column = "Email", Message = "Required" },
            new() { RowNumber = 4, Column = "Amount", Message = "Must be positive" }
        };
        var emailErrors = errors.Where(e => e.Column == "Email").ToList();
        emailErrors.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedFilteringTests
{
    [Fact]
    public void Filter_DashboardMetrics_By_Value()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m }
        };
        var highValueMetrics = metrics.Where(m => m.Value > 50000).ToList();
        highValueMetrics.Should().HaveCount(2);
    }
}
