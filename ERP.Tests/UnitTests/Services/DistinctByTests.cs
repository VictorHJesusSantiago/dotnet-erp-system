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

public class ApiResponseAdvancedDistinctByTestsFromDistinctByTests
{
    [Fact]
    public void DistinctBy_ApiResponses()
    {
        var responses = new List<ApiResponse<EmployeeListDto>>
        {
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "John" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "HR", FirstName = "Jane" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Engineering", FirstName = "Bob" }),
            ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { Department = "Sales", FirstName = "Alice" })
        };
        var distinct = responses.DistinctBy(r => r.Data.Department).ToList();
        distinct.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedDistinctByTestsFromDistinctByTests
{
    [Fact]
    public void DistinctBy_PaginatedList_Items()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", Category = "Electronics" },
            new() { Id = Guid.NewGuid(), SKU = "SKU002", Name = "Product B", Category = "Clothing" },
            new() { Id = Guid.NewGuid(), SKU = "SKU003", Name = "Product C", Category = "Electronics" },
            new() { Id = Guid.NewGuid(), SKU = "SKU004", Name = "Product D", Category = "Food" }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 4, 1, 10);
        var distinct = result.Items.DistinctBy(p => p.Category).ToList();
        distinct.Should().HaveCount(3);
    }
}

public class ChartDataAdvancedDistinctByTests
{
    [Fact]
    public void DistinctBy_ChartData_Datasets()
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
        var distinct = chart.Datasets.DistinctBy(d => d.Data.Sum() > 100000).ToList();
        distinct.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedDistinctByTestsFromDistinctByTests
{
    [Fact]
    public void DistinctBy_ImportErrors()
    {
        var errors = Enumerable.Range(1, 10).Select(i => new ImportError
        {
            RowNumber = i,
            Column = i % 3 == 0 ? "Email" : i % 3 == 1 ? "Phone" : "Amount",
            Message = $"Error {i}"
        }).ToList();
        var distinct = errors.DistinctBy(e => e.Column).ToList();
        distinct.Should().HaveCount(3);
    }
}

public class DashboardMetricAdvancedDistinctByTestsFromDistinctByTests
{
    [Fact]
    public void DistinctBy_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 9).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}",
            Value = i * 1000m,
            Color = i % 3 == 0 ? "green" : i % 3 == 1 ? "red" : "blue"
        }).ToList();
        var distinct = metrics.DistinctBy(m => m.Color).ToList();
        distinct.Should().HaveCount(3);
    }
}
