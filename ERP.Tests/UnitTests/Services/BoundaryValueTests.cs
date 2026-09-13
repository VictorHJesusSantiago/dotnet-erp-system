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

public class ApiResponseBoundaryTests
{
    [Fact]
    public void ApiResponse_Should_Handle_Max_Int_Value()
    {
        var response = ApiResponse<int>.Ok(int.MaxValue);
        response.Data.Should().Be(int.MaxValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Min_Int_Value()
    {
        var response = ApiResponse<int>.Ok(int.MinValue);
        response.Data.Should().Be(int.MinValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Max_Decimal_Value()
    {
        var response = ApiResponse<decimal>.Ok(decimal.MaxValue);
        response.Data.Should().Be(decimal.MaxValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Min_Decimal_Value()
    {
        var response = ApiResponse<decimal>.Ok(decimal.MinValue);
        response.Data.Should().Be(decimal.MinValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Zero_Value()
    {
        var response = ApiResponse<int>.Ok(0);
        response.Data.Should().Be(0);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Negative_Value()
    {
        var response = ApiResponse<int>.Ok(-42);
        response.Data.Should().Be(-42);
    }
}

public class PaginatedListBoundaryTests
{
    [Fact]
    public void PaginatedList_Should_Handle_Max_Page_Size()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, 1, int.MaxValue);
        result.PageSize.Should().Be(int.MaxValue);
    }

    [Fact]
    public void PaginatedList_Should_Handle_Max_Page_Number()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, int.MaxValue, 10);
        result.Page.Should().Be(int.MaxValue);
    }

    [Fact]
    public void PaginatedList_Should_Handle_Max_Total_Count()
    {
        var result = PaginatedList<string>.Create(new List<string>(), int.MaxValue, 1, 10);
        result.TotalCount.Should().Be(int.MaxValue);
    }
}

public class ChartDataBoundaryTests
{
    [Fact]
    public void ChartData_Should_Handle_Max_Decimal_Values()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Max" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Max", Data = new List<decimal> { decimal.MaxValue } }
            }
        };
        chart.Datasets[0].Data[0].Should().Be(decimal.MaxValue);
    }

    [Fact]
    public void ChartData_Should_Handle_Min_Decimal_Values()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Min" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Min", Data = new List<decimal> { decimal.MinValue } }
            }
        };
        chart.Datasets[0].Data[0].Should().Be(decimal.MinValue);
    }
}

public class ImportErrorBoundaryTests
{
    [Fact]
    public void ImportError_Should_Handle_Max_Row_Number()
    {
        var error = new ImportError { RowNumber = int.MaxValue };
        error.RowNumber.Should().Be(int.MaxValue);
    }

    [Fact]
    public void ImportError_Should_Handle_Max_Message_Length()
    {
        var longMessage = new string('X', 10000);
        var error = new ImportError { RowNumber = 1, Message = longMessage };
        error.Message.Should().HaveLength(10000);
    }
}

public class DashboardMetricBoundaryTests
{
    [Fact]
    public void DashboardMetricDto_Should_Handle_Max_Value()
    {
        var metric = new DashboardMetricDto { Value = decimal.MaxValue };
        metric.Value.Should().Be(decimal.MaxValue);
    }

    [Fact]
    public void DashboardMetricDto_Should_Handle_Min_Value()
    {
        var metric = new DashboardMetricDto { Value = decimal.MinValue };
        metric.Value.Should().Be(decimal.MinValue);
    }
}
