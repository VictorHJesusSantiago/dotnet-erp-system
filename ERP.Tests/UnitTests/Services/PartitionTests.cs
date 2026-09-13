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

public class ApiResponseAdvancedPartitionTests
{
    [Fact]
    public void Partition_ApiResponses_By_Success()
    {
        var responses = new List<ApiResponse<int>>
        {
            ApiResponse<int>.Ok(1),
            ApiResponse.Fail("Error"),
            ApiResponse<int>.Ok(3),
            ApiResponse.Fail("Error2")
        };
        var (successful, failed) = responses.Partition(r => r.Success);
        successful.Should().HaveCount(2);
        failed.Should().HaveCount(2);
    }
}

public class PaginatedListAdvancedPartitionTests
{
    [Fact]
    public void Partition_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var (expensive, cheap) = result.Items.Partition(p => p.UnitPrice > 50);
        expensive.Should().HaveCount(5);
        cheap.Should().HaveCount(5);
    }
}

public class ChartDataAdvancedPartitionTests
{
    [Fact]
    public void Partition_ChartData_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000 } },
                new() { Label = "Expenses", Data = new List<decimal> { 80000, 90000 } },
                new() { Label = "Profit", Data = new List<decimal> { 20000, 30000 } }
            }
        };
        var (profitable, nonProfitable) = chart.Datasets.Partition(d => d.Data.Sum() > 100000);
        profitable.Should().HaveCount(1);
        nonProfitable.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedPartitionTests
{
    [Fact]
    public void Partition_ImportErrors_By_Column()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 1, Column = "Email", Message = "Invalid email" },
            new() { RowNumber = 2, Column = "Phone", Message = "Invalid phone" },
            new() { RowNumber = 3, Column = "Email", Message = "Required" },
            new() { RowNumber = 4, Column = "Amount", Message = "Must be positive" }
        };
        var (emailErrors, otherErrors) = errors.Partition(e => e.Column == "Email");
        emailErrors.Should().HaveCount(2);
        otherErrors.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedPartitionTests
{
    [Fact]
    public void Partition_DashboardMetrics_By_Value()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m },
            new() { Title = "Expenses", Value = 80000m },
            new() { Title = "Profit", Value = 20000m },
            new() { Title = "Tax", Value = 15000m }
        };
        var (high, low) = metrics.Partition(m => m.Value > 50000);
        high.Should().HaveCount(2);
        low.Should().HaveCount(2);
    }
}
