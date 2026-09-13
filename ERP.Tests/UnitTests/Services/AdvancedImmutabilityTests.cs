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

public class ApiResponseAdvancedImmutabilityTests
{
    [Fact]
    public void ApiResponse_CreatedAt_Can_Be_Set()
    {
        var response = ApiResponse<int>.Ok(42);
        response.CreatedAt = DateTime.UtcNow;
        response.CreatedAt.Should().NotBe(default);
    }

    [Fact]
    public void ApiResponse_Message_Can_Be_Changed()
    {
        var response = ApiResponse<int>.Ok(42, "Original");
        response.Message = "Modified";
        response.Message.Should().Be("Modified");
    }

    [Fact]
    public void ApiResponse_Data_Can_Be_Changed()
    {
        var response = ApiResponse<int>.Ok(42);
        response.Data = 100;
        response.Data.Should().Be(100);
    }
}

public class PaginatedListAdvancedImmutabilityTests
{
    [Fact]
    public void PaginatedList_Items_Can_Be_Modified()
    {
        var items = new List<string> { "a", "b", "c" };
        var result = PaginatedList<string>.Create(items, 3, 1, 10);
        result.Items[0] = "x";
        result.Items[0].Should().Be("x");
    }

    [Fact]
    public void PaginatedList_TotalCount_Can_Be_Set()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 100, 1, 10);
        result.TotalCount = 200;
        result.TotalCount.Should().Be(200);
    }
}

public class ChartDataAdvancedImmutabilityTests
{
    [Fact]
    public void ChartData_Labels_Can_Be_Modified()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" }
        };
        chart.Labels[0] = "Quarter 1";
        chart.Labels[0].Should().Be("Quarter 1");
    }

    [Fact]
    public void ChartData_Datasets_Can_Be_Modified()
    {
        var chart = new ChartDataDto
        {
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000 } }
            }
        };
        chart.Datasets[0].Label = "Expenses";
        chart.Datasets[0].Label.Should().Be("Expenses");
    }
}

public class ImportErrorAdvancedImmutabilityTests
{
    [Fact]
    public void ImportError_Message_Can_Be_Changed()
    {
        var error = new ImportError { RowNumber = 1, Message = "Original" };
        error.Message = "Modified";
        error.Message.Should().Be("Modified");
    }

    [Fact]
    public void ImportResult_Errors_Can_Be_Modified()
    {
        var result = new ImportResult
        {
            Errors = new List<ImportError> { new() { RowNumber = 1, Message = "Error 1" } }
        };
        result.Errors.Add(new ImportError { RowNumber = 2, Message = "Error 2" });
        result.Errors.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedImmutabilityTests
{
    [Fact]
    public void DashboardMetricDto_Value_Can_Be_Changed()
    {
        var metric = new DashboardMetricDto { Value = 100m };
        metric.Value = 200m;
        metric.Value.Should().Be(200m);
    }

    [Fact]
    public void DashboardMetricDto_Title_Can_Be_Changed()
    {
        var metric = new DashboardMetricDto { Title = "Revenue" };
        metric.Title = "Expenses";
        metric.Title.Should().Be("Expenses");
    }
}
