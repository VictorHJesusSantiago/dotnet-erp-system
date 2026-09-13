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

public class ApiResponseAdvancedTypeSafetyTests
{
    [Fact]
    public void ApiResponse_Should_Be_Type_Safe_With_Complex_Types()
    {
        var intResponse = ApiResponse<int>.Ok(42);
        var stringResponse = ApiResponse<string>.Ok("hello");
        var listResponse = ApiResponse<List<int>>.Ok(new List<int> { 1, 2, 3 });
        var dictResponse = ApiResponse<Dictionary<string, int>>.Ok(new Dictionary<string, int> { ["key"] = 1 });
        intResponse.Data.Should().BeOfType<int>();
        stringResponse.Data.Should().BeOfType<string>();
        listResponse.Data.Should().BeOfType<List<int>>();
        dictResponse.Data.Should().BeOfType<Dictionary<string, int>>();
    }

    [Fact]
    public void ApiResponse_Should_Be_Type_Safe_With_Null()
    {
        var response = ApiResponse<string?>.Ok(null);
        response.Data.Should().BeNull();
    }

    [Fact]
    public void ApiResponse_Should_Be_Type_Safe_With_Empty()
    {
        var response = ApiResponse<List<string>>.Ok(new List<string>());
        response.Data.Should().BeEmpty();
    }
}

public class PaginatedListAdvancedTypeSafetyTests
{
    [Fact]
    public void PaginatedList_Should_Be_Type_Safe_With_Complex_Types()
    {
        var intPaged = PaginatedList<int>.Create(new List<int> { 1, 2, 3 }, 10, 1, 5);
        var stringPaged = PaginatedList<string>.Create(new List<string> { "a", "b" }, 10, 1, 5);
        var productPaged = PaginatedList<ProductListDto>.Create(new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Widget" }
        }, 10, 1, 5);
        intPaged.Items.Should().AllBeOfType<int>();
        stringPaged.Items.Should().AllBeOfType<string>();
        productPaged.Items.Should().AllBeOfType<ProductListDto>();
    }

    [Fact]
    public void PaginatedList_Should_Be_Type_Safe_With_Empty()
    {
        var paged = PaginatedList<string>.Create(new List<string>(), 0, 1, 10);
        paged.Items.Should().BeEmpty();
    }
}

public class ChartDataAdvancedTypeSafetyTests
{
    [Fact]
    public void ChartDatasetDto_Should_Be_Type_Safe()
    {
        var dataset = new ChartDatasetDto
        {
            Label = "Revenue",
            Data = new List<decimal> { 10000m, 12000m, 11500m }
        };
        dataset.Data.Should().AllBeOfType<decimal>();
    }

    [Fact]
    public void ChartDataDto_Should_Be_Type_Safe()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        chart.Labels.Should().AllBeOfType<string>();
        chart.Datasets.Should().AllBeOfType<ChartDatasetDto>();
    }
}

public class ImportErrorAdvancedTypeSafetyTests
{
    [Fact]
    public void ImportError_Should_Be_Type_Safe()
    {
        var error = new ImportError
        {
            RowNumber = 42,
            Message = "Invalid data",
            Column = "Email",
            Value = "invalid-email"
        };
        error.RowNumber.Should().BeOfType<int>();
        error.Message.Should().BeOfType<string>();
    }

    [Fact]
    public void ImportResult_Should_Be_Type_Safe()
    {
        var result = new ImportResult
        {
            TotalRows = 100,
            SuccessCount = 80,
            ErrorCount = 20,
            Errors = new List<ImportError>
            {
                new() { RowNumber = 1, Message = "Error 1" },
                new() { RowNumber = 2, Message = "Error 2" }
            }
        };
        result.Errors.Should().AllBeOfType<ImportError>();
    }
}

public class DashboardMetricAdvancedTypeSafetyTests
{
    [Fact]
    public void DashboardMetricDto_Should_Be_Type_Safe()
    {
        var metric = new DashboardMetricDto
        {
            Title = "Revenue",
            Value = 1000000m,
            PreviousValue = 850000m,
            Icon = "dollar-sign",
            Color = "green"
        };
        metric.Value.Should().BeOfType<decimal>();
        metric.PreviousValue.Should().BeOfType<decimal>();
    }
}
