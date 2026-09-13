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

public class ApiResponseAdvancedBoundaryTests
{
    [Fact]
    public void ApiResponse_Should_Handle_Max_Long_Value()
    {
        var response = ApiResponse<long>.Ok(long.MaxValue);
        response.Data.Should().Be(long.MaxValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Min_Long_Value()
    {
        var response = ApiResponse<long>.Ok(long.MinValue);
        response.Data.Should().Be(long.MinValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Max_Double_Value()
    {
        var response = ApiResponse<double>.Ok(double.MaxValue);
        response.Data.Should().Be(double.MaxValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Min_Double_Value()
    {
        var response = ApiResponse<double>.Ok(double.MinValue);
        response.Data.Should().Be(double.MinValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Max_Float_Value()
    {
        var response = ApiResponse<float>.Ok(float.MaxValue);
        response.Data.Should().Be(float.MaxValue);
    }

    [Fact]
    public void ApiResponse_Should_Handle_Min_Float_Value()
    {
        var response = ApiResponse<float>.Ok(float.MinValue);
        response.Data.Should().Be(float.MinValue);
    }
}

public class PaginatedListAdvancedBoundaryTests
{
    [Fact]
    public void PaginatedList_Should_Handle_Max_Long_TotalCount()
    {
        var result = PaginatedList<string>.Create(new List<string>(), long.MaxValue, 1, 10);
        result.TotalCount.Should().Be(long.MaxValue);
    }

    [Fact]
    public void PaginatedList_Should_Handle_Max_Int_PageSize()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, 1, int.MaxValue);
        result.PageSize.Should().Be(int.MaxValue);
    }

    [Fact]
    public void PaginatedList_Should_Handle_Max_Int_PageNumber()
    {
        var result = PaginatedList<string>.Create(new List<string>(), 0, int.MaxValue, 10);
        result.Page.Should().Be(int.MaxValue);
    }
}

public class ChartDataAdvancedBoundaryTests
{
    [Fact]
    public void ChartData_Should_Handle_Max_Long_Values()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Max" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Max", Data = new List<decimal> { (decimal)long.MaxValue } }
            }
        };
        chart.Datasets[0].Data[0].Should().Be((decimal)long.MaxValue);
    }

    [Fact]
    public void ChartData_Should_Handle_Min_Long_Values()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Min" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Min", Data = new List<decimal> { (decimal)long.MinValue } }
            }
        };
        chart.Datasets[0].Data[0].Should().Be((decimal)long.MinValue);
    }
}

public class ImportErrorAdvancedBoundaryTests
{
    [Fact]
    public void ImportError_Should_Handle_Max_Int_RowNumber()
    {
        var error = new ImportError { RowNumber = int.MaxValue };
        error.RowNumber.Should().Be(int.MaxValue);
    }

    [Fact]
    public void ImportError_Should_Handle_Very_Long_Column_Name()
    {
        var longColumn = new string('X', 1000);
        var error = new ImportError { RowNumber = 1, Column = longColumn };
        error.Column.Should().HaveLength(1000);
    }
}

public class DashboardMetricAdvancedBoundaryTests
{
    [Fact]
    public void DashboardMetricDto_Should_Handle_Max_Decimal_Value()
    {
        var metric = new DashboardMetricDto { Value = decimal.MaxValue, PreviousValue = decimal.MaxValue - 1 };
        metric.Value.Should().Be(decimal.MaxValue);
    }

    [Fact]
    public void DashboardMetricDto_Should_Handle_Min_Decimal_Value()
    {
        var metric = new DashboardMetricDto { Value = decimal.MinValue, PreviousValue = decimal.MinValue + 1 };
        metric.Value.Should().Be(decimal.MinValue);
    }
}
