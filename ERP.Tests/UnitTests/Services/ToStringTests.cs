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

public class ApiResponseToStringTests
{
    [Fact]
    public void ApiResponse_Ok_ToString_Should_Be_Descriptive()
    {
        var response = ApiResponse<int>.Ok(42);
        response.ToString().Should().Contain("42");
    }

    [Fact]
    public void ApiResponse_Fail_ToString_Should_Be_Descriptive()
    {
        var response = ApiResponse.Fail("Error occurred");
        response.ToString().Should().Contain("Error occurred");
    }

    [Fact]
    public void ApiResponse_With_Message_ToString_Should_Be_Descriptive()
    {
        var response = ApiResponse<int>.Ok(42, "Operation successful");
        response.ToString().Should().Contain("Operation successful");
    }
}

public class PaginatedListToStringTests
{
    [Fact]
    public void PaginatedList_ToString_Should_Be_Descriptive()
    {
        var result = PaginatedList<string>.Create(new List<string> { "a", "b" }, 10, 1, 5);
        result.ToString().Should().NotBeNullOrEmpty();
    }
}

public class ChartDataToStringTests
{
    [Fact]
    public void ChartData_ToString_Should_Be_Descriptive()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto> { new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000 } } }
        };
        chart.ToString().Should().NotBeNullOrEmpty();
    }
}

public class ImportErrorToStringTests
{
    [Fact]
    public void ImportError_ToString_Should_Be_Descriptive()
    {
        var error = new ImportError { RowNumber = 42, Message = "Invalid data" };
        error.ToString().Should().Contain("42");
    }

    [Fact]
    public void ImportResult_ToString_Should_Be_Descriptive()
    {
        var result = new ImportResult { TotalRows = 100, SuccessCount = 80, ErrorCount = 20 };
        result.ToString().Should().NotBeNullOrEmpty();
    }
}

public class DashboardMetricToStringTests
{
    [Fact]
    public void DashboardMetricDto_ToString_Should_Be_Descriptive()
    {
        var metric = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        metric.ToString().Should().NotBeNullOrEmpty();
    }
}
