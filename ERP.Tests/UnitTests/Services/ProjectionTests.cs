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

public class ApiResponseAdvancedProjectionTests
{
    [Fact]
    public void Project_ApiResponse_Data()
    {
        var response = ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            Department = "Engineering"
        });
        var projected = new { response.Data.EmployeeCode, response.Data.FirstName };
        projected.EmployeeCode.Should().Be("EMP001");
        projected.FirstName.Should().Be("John");
    }
}

public class PaginatedListAdvancedProjectionTests
{
    [Fact]
    public void Project_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m,
            TotalStock = i * 100
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var projected = result.Items.Select(p => new { p.SKU, p.Name, p.UnitPrice }).ToList();
        projected.Should().HaveCount(10);
        projected[0].SKU.Should().Be("SKU001");
    }
}

public class ChartDataAdvancedProjectionTests
{
    [Fact]
    public void Project_ChartData_Datasets()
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
        var projected = chart.Datasets.Select(d => new { d.Label, Total = d.Data.Sum() }).ToList();
        projected.Should().HaveCount(2);
        projected[0].Label.Should().Be("Revenue");
        projected[0].Total.Should().Be(485000m);
    }
}

public class ImportErrorAdvancedProjectionTests
{
    [Fact]
    public void Project_ImportErrors()
    {
        var errors = new List<ImportError>
        {
            new() { RowNumber = 1, Column = "Email", Message = "Invalid email" },
            new() { RowNumber = 2, Column = "Phone", Message = "Invalid phone" },
            new() { RowNumber = 3, Column = "Email", Message = "Required" }
        };
        var projected = errors.Select(e => new { e.RowNumber, e.Column }).ToList();
        projected.Should().HaveCount(3);
        projected[0].Column.Should().Be("Email");
    }
}

public class DashboardMetricAdvancedProjectionTests
{
    [Fact]
    public void Project_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>
        {
            new() { Title = "Revenue", Value = 100000m, PreviousValue = 80000m },
            new() { Title = "Expenses", Value = 80000m, PreviousValue = 70000m },
            new() { Title = "Profit", Value = 20000m, PreviousValue = 10000m }
        };
        var projected = metrics.Select(m => new
        {
            m.Title,
            Change = m.PreviousValue.HasValue ? ((m.Value - m.PreviousValue.Value) / m.PreviousValue.Value * 100) : 0m
        }).ToList();
        projected.Should().HaveCount(3);
        projected[0].Title.Should().Be("Revenue");
    }
}
