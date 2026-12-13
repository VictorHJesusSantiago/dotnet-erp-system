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

public class ApiResponseAdvancedDefaultIfEmptyTestsFromDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_ApiResponses()
    {
        var responses = new List<ApiResponse<int>>();
        var result = responses.DefaultIfEmpty(ApiResponse<int>.Ok(0)).ToList();
        result.Should().HaveCount(1);
        result[0].Data.Should().Be(0);
    }

    [Fact]
    public void DefaultIfEmpty_Non_Empty_ApiResponses()
    {
        var responses = new List<ApiResponse<int>> { ApiResponse<int>.Ok(42) };
        var result = responses.DefaultIfEmpty(ApiResponse<int>.Ok(0)).ToList();
        result.Should().HaveCount(1);
        result[0].Data.Should().Be(42);
    }
}

public class PaginatedListAdvancedDefaultIfEmptyTestsFromDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_PaginatedList_Items()
    {
        var items = new List<ProductListDto>();
        var result = PaginatedList<ProductListDto>.Create(items, 0, 1, 10);
        var defaulted = result.Items.DefaultIfEmpty(new ProductListDto { SKU = "DEFAULT", Name = "Default Product" }).ToList();
        defaulted.Should().HaveCount(1);
        defaulted[0].SKU.Should().Be("DEFAULT");
    }
}

public class ChartDataAdvancedDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_ChartData_Labels()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string>(),
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal>() }
            }
        };
        var defaulted = chart.Labels.DefaultIfEmpty("No Data").ToList();
        defaulted.Should().HaveCount(1);
        defaulted[0].Should().Be("No Data");
    }
}

public class ImportErrorAdvancedDefaultIfEmptyTestsFromDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_ImportErrors()
    {
        var errors = new List<ImportError>();
        var defaulted = errors.DefaultIfEmpty(new ImportError { RowNumber = 0, Message = "No errors" }).ToList();
        defaulted.Should().HaveCount(1);
        defaulted[0].Message.Should().Be("No errors");
    }
}

public class DashboardMetricAdvancedDefaultIfEmptyTestsFromDefaultIfEmptyTests
{
    [Fact]
    public void DefaultIfEmpty_DashboardMetrics()
    {
        var metrics = new List<DashboardMetricDto>();
        var defaulted = metrics.DefaultIfEmpty(new DashboardMetricDto { Title = "Default", Value = 0m }).ToList();
        defaulted.Should().HaveCount(1);
        defaulted[0].Title.Should().Be("Default");
    }
}
