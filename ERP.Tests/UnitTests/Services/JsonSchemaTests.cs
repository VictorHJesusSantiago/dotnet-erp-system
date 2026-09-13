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

public class ApiResponseAdvancedJsonSchemaTests
{
    [Fact]
    public void ApiResponse_Should_Have_All_Required_Properties()
    {
        var response = ApiResponse<int>.Ok(42);
        var json = System.Text.Json.JsonSerializer.Serialize(response);
        json.Should().Contain("success");
        json.Should().Contain("data");
        json.Should().Contain("message");
        json.Should().Contain("errors");
    }

    [Fact]
    public void ApiResponse_Should_Have_Correct_Types()
    {
        var response = ApiResponse<int>.Ok(42);
        var json = System.Text.Json.JsonSerializer.Serialize(response);
        json.Should().Contain("\"success\":true");
        json.Should().Contain("\"data\":42");
    }
}

public class PaginatedListAdvancedJsonSchemaTests
{
    [Fact]
    public void PaginatedList_Should_Have_All_Required_Properties()
    {
        var paged = PaginatedList<string>.Create(new List<string> { "a" }, 10, 1, 5);
        var json = System.Text.Json.JsonSerializer.Serialize(paged);
        json.Should().Contain("items");
        json.Should().Contain("totalCount");
        json.Should().Contain("totalPages");
        json.Should().Contain("page");
        json.Should().Contain("pageSize");
        json.Should().Contain("hasPreviousPage");
        json.Should().Contain("hasNextPage");
    }

    [Fact]
    public void PaginatedList_Should_Have_Correct_Types()
    {
        var paged = PaginatedList<string>.Create(new List<string> { "a" }, 10, 1, 5);
        var json = System.Text.Json.JsonSerializer.Serialize(paged);
        json.Should().Contain("\"totalCount\":10");
        json.Should().Contain("\"totalPages\":2");
        json.Should().Contain("\"page\":1");
        json.Should().Contain("\"pageSize\":5");
    }
}

public class ChartDataAdvancedJsonSchemaTests
{
    [Fact]
    public void ChartData_Should_Have_All_Required_Properties()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000 } } }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart);
        json.Should().Contain("labels");
        json.Should().Contain("datasets");
    }

    [Fact]
    public void ChartData_Should_Have_Correct_Types()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000 } } }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart);
        json.Should().Contain("\"label\":\"Revenue\"");
    }
}

public class ImportErrorAdvancedJsonSchemaTests
{
    [Fact]
    public void ImportError_Should_Have_All_Required_Properties()
    {
        var error = new ImportError { RowNumber = 42, Message = "Invalid data", Column = "Email", Value = "invalid" };
        var json = System.Text.Json.JsonSerializer.Serialize(error);
        json.Should().Contain("rowNumber");
        json.Should().Contain("message");
        json.Should().Contain("column");
        json.Should().Contain("value");
    }

    [Fact]
    public void ImportResult_Should_Have_All_Required_Properties()
    {
        var result = new ImportResult { TotalRows = 100, SuccessCount = 80, ErrorCount = 20 };
        var json = System.Text.Json.JsonSerializer.Serialize(result);
        json.Should().Contain("totalRows");
        json.Should().Contain("successCount");
        json.Should().Contain("errorCount");
        json.Should().Contain("errors");
    }
}

public class DashboardMetricAdvancedJsonSchemaTests
{
    [Fact]
    public void DashboardMetricDto_Should_Have_All_Required_Properties()
    {
        var metric = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        var json = System.Text.Json.JsonSerializer.Serialize(metric);
        json.Should().Contain("title");
        json.Should().Contain("value");
        json.Should().Contain("previousValue");
        json.Should().Contain("icon");
        json.Should().Contain("color");
    }
}
