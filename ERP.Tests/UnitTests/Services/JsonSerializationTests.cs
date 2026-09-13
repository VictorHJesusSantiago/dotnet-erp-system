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

public class DtoJsonConverterTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    [Fact]
    public void ApiResponse_Should_Serialize_With_Null_Data()
    {
        var response = ApiResponse<object?>.Ok(null);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("success");
        json.Should().Contain("true");
    }

    [Fact]
    public void ApiResponse_Should_Serialize_With_Error()
    {
        var response = ApiResponse.Fail("Something went wrong");
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("Something went wrong");
    }

    [Fact]
    public void PaginatedList_Should_Serialize_Correctly()
    {
        var items = Enumerable.Range(1, 3).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D3}",
            FirstName = $"First{i}",
            LastName = $"Last{i}"
        }).ToList();
        var paged = PaginatedList<EmployeeListDto>.Create(items, 100, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        json.Should().Contain("totalCount");
        json.Should().Contain("totalPages");
    }

    [Fact]
    public void ChartData_Should_Serialize_With_Decimal_Values()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000.50m, 120000.75m, 115000.25m, 150000.00m } }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart, _options);
        json.Should().Contain("100000.5");
        json.Should().Contain("120000.75");
    }

    [Fact]
    public void ImportResult_Should_Serialize_With_Empty_Errors()
    {
        var result = new ImportResult
        {
            TotalRows = 100,
            SuccessCount = 100,
            ErrorCount = 0,
            Errors = new List<ImportError>()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(result, _options);
        json.Should().Contain("errors");
        json.Should().Contain("[]");
    }

    [Fact]
    public void DashboardMetricDto_Should_Serialize_Correctly()
    {
        var metric = new DashboardMetricDto
        {
            Title = "Revenue",
            Value = 1000000m,
            PreviousValue = 850000m,
            Icon = "dollar-sign",
            Color = "green"
        };
        var json = System.Text.Json.JsonSerializer.Serialize(metric, _options);
        json.Should().Contain("revenue");
        json.Should().Contain("1000000");
    }

    [Fact]
    public void CustomerAgingReportDto_Should_Serialize_Correctly()
    {
        var report = new CustomerAgingReportDto
        {
            CustomerName = "Acme Corp",
            CustomerCode = "CUST001",
            Current = 10000m,
            Days30 = 5000m,
            Days60 = 2000m,
            Days90 = 1000m,
            Over90 = 500m,
            Total = 18500m
        };
        var json = System.Text.Json.JsonSerializer.Serialize(report, _options);
        json.Should().Contain("current");
        json.Should().Contain("18500");
    }
}

public class DtoPropertyNamingTests
{
    [Fact]
    public void All_Dtos_Should_Have_CamelCase_Properties_In_Json()
    {
        var options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        };

        var employee = new EmployeeListDto { Id = Guid.NewGuid(), EmployeeCode = "EMP001", FirstName = "John", LastName = "Doe" };
        var json = System.Text.Json.JsonSerializer.Serialize(employee, options);
        json.Should().Contain("employeeCode");
        json.Should().Contain("firstName");
        json.Should().Contain("lastName");
    }

    [Fact]
    public void ApiResponse_Should_Use_CamelCase()
    {
        var options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        };
        var response = ApiResponse<int>.Ok(42);
        var json = System.Text.Json.JsonSerializer.Serialize(response, options);
        json.Should().Contain("success");
        json.Should().Contain("data");
        json.Should().NotContain("Success");
    }

    [Fact]
    public void PaginatedList_Should_Use_CamelCase()
    {
        var options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        };
        var paged = PaginatedList<string>.Create(new List<string> { "a" }, 10, 1, 5);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, options);
        json.Should().Contain("totalCount");
        json.Should().Contain("totalPages");
        json.Should().NotContain("TotalCount");
    }
}
