using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.CRM;
using ERP.Application.DTOs.Manufacturing;
using ERP.Application.DTOs.SupplyChain;
using ERP.Application.DTOs.DocumentManagement;
using ERP.Application.DTOs.Reporting;
using ERP.Application.DTOs.UserManagement;
using ERP.Application.DTOs.Settings;
using ERP.Application.DTOs.Email;
using ERP.Application.DTOs.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class DtoComplexSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    [Fact]
    public void ApiResponse_With_Complex_Data_Should_Serialize()
    {
        var response = ApiResponse<List<EmployeeListDto>>.Ok(new List<EmployeeListDto>
        {
            new() { Id = Guid.NewGuid(), EmployeeCode = "EMP001", FirstName = "John", LastName = "Doe" },
            new() { Id = Guid.NewGuid(), EmployeeCode = "EMP002", FirstName = "Jane", LastName = "Smith" }
        });
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("EMP001");
        json.Should().Contain("EMP002");
    }

    [Fact]
    public void PaginatedList_With_Complex_Data_Should_Serialize()
    {
        var items = Enumerable.Range(1, 10).Select(i => new CustomerListDto
        {
            Id = Guid.NewGuid(),
            CustomerCode = $"CUST{i:D3}",
            Name = $"Customer {i}",
            Email = $"customer{i}@test.com",
            Phone = $"+1-555-{i:D4}",
            TotalOrders = i * 5,
            TotalSpent = i * 1000m,
            IsActive = true
        }).ToList();
        var paged = PaginatedList<CustomerListDto>.Create(items, 50, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        json.Should().Contain("CUST001");
        json.Should().Contain("CUST010");
    }

    [Fact]
    public void ChartDataDto_With_Multiple_Datasets_Should_Serialize()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Jan", "Feb", "Mar", "Apr", "May", "Jun" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000, 11000, 15000, 14000, 18000 } },
                new() { Label = "Expenses", Data = new List<decimal> { 8000, 9000, 8500, 10000, 9500, 11000 } },
                new() { Label = "Profit", Data = new List<decimal> { 2000, 3000, 2500, 5000, 4500, 7000 } }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart, _options);
        json.Should().Contain("Revenue");
        json.Should().Contain("Expenses");
        json.Should().Contain("Profit");
    }

    [Fact]
    public void DashboardConfigurationDto_With_Widgets_Should_Serialize()
    {
        var config = new DashboardConfigurationDto
        {
            Id = Guid.NewGuid(),
            Name = "Executive Dashboard",
            Description = "High-level executive view",
            IsDefault = true,
            IsShared = true,
            Layout = "grid",
            Widgets = new List<DashboardWidgetDto>
            {
                new() { Id = Guid.NewGuid(), Type = "metric", Title = "Revenue", Position = 1, Width = 2, Height = 1 },
                new() { Id = Guid.NewGuid(), Type = "chart", Title = "Sales Trend", Position = 2, Width = 4, Height = 2 },
                new() { Id = Guid.NewGuid(), Type = "table", Title = "Top Products", Position = 3, Width = 3, Height = 2 }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(config, _options);
        json.Should().Contain("Executive Dashboard");
        json.Should().Contain("Revenue");
        json.Should().Contain("Sales Trend");
    }

    [Fact]
    public void ImportResult_With_Many_Errors_Should_Serialize()
    {
        var result = new ImportResult
        {
            TotalRows = 100,
            SuccessCount = 80,
            ErrorCount = 20,
            Errors = Enumerable.Range(1, 20).Select(i => new ImportError
            {
                RowNumber = i * 5,
                Message = $"Validation error at row {i * 5}: Invalid data format",
                Column = "Email",
                Value = "invalid-email"
            }).ToList()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(result, _options);
        json.Should().Contain("Validation error");
        json.Should().Contain("80");
    }

    [Fact]
    public void ReportDto_With_Parameters_Should_Serialize()
    {
        var report = new ReportDto
        {
            Id = Guid.NewGuid(),
            ReportCode = "RPT001",
            Name = "Sales Summary Report",
            Description = "Monthly sales summary with detailed breakdown",
            Category = "Sales",
            Type = "Summary",
            Parameters = new List<ReportParameterDto>
            {
                new() { Name = "StartDate", Type = "Date", Required = true, DefaultValue = "2024-01-01" },
                new() { Name = "EndDate", Type = "Date", Required = true, DefaultValue = "2024-12-31" },
                new() { Name = "Department", Type = "String", Required = false, Options = new List<ReportParameterOptionDto>
                {
                    new() { Value = "All", Label = "All Departments" },
                    new() { Value = "Engineering", Label = "Engineering" },
                    new() { Value = "Sales", Label = "Sales" }
                }}
            },
            IsScheduled = true,
            ScheduleCron = "0 0 1 * *"
        };
        var json = System.Text.Json.JsonSerializer.Serialize(report, _options);
        json.Should().Contain("Sales Summary Report");
        json.Should().Contain("StartDate");
        json.Should().Contain("EndDate");
    }
}
