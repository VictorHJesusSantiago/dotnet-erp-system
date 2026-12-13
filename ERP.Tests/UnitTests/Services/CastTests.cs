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

public class ApiResponseAdvancedCastTestsFromCastTests
{
    [Fact]
    public void Cast_ApiResponses()
    {
        var responses = new List<object>
        {
            ApiResponse<int>.Ok(1),
            ApiResponse<int>.Ok(2),
            ApiResponse<int>.Ok(3)
        };
        var casted = responses.Cast<ApiResponse<int>>().ToList();
        casted.Should().HaveCount(3);
        casted[0].Data.Should().Be(1);
    }
}

public class PaginatedListAdvancedCastTestsFromCastTests
{
    [Fact]
    public void Cast_PaginatedList_Items()
    {
        var items = new List<object>
        {
            new ProductListDto { SKU = "SKU001", Name = "Product 1" },
            new ProductListDto { SKU = "SKU002", Name = "Product 2" }
        };
        var casted = items.Cast<ProductListDto>().ToList();
        casted.Should().HaveCount(2);
        casted[0].SKU.Should().Be("SKU001");
    }
}

public class ChartDataAdvancedCastTests
{
    [Fact]
    public void Cast_ChartData_Datasets()
    {
        var datasets = new List<object>
        {
            new ChartDatasetDto { Label = "Revenue", Data = new List<decimal> { 100000 } },
            new ChartDatasetDto { Label = "Expenses", Data = new List<decimal> { 80000 } }
        };
        var casted = datasets.Cast<ChartDatasetDto>().ToList();
        casted.Should().HaveCount(2);
        casted[0].Label.Should().Be("Revenue");
    }
}

public class ImportErrorAdvancedCastTestsFromCastTests
{
    [Fact]
    public void Cast_ImportErrors()
    {
        var errors = new List<object>
        {
            new ImportError { RowNumber = 1, Message = "Error 1" },
            new ImportError { RowNumber = 2, Message = "Error 2" }
        };
        var casted = errors.Cast<ImportError>().ToList();
        casted.Should().HaveCount(2);
        casted[0].RowNumber.Should().Be(1);
    }
}

public class DashboardMetricAdvancedCastTestsFromCastTests
{
    [Fact]
    public void Cast_DashboardMetrics()
    {
        var metrics = new List<object>
        {
            new DashboardMetricDto { Title = "Revenue", Value = 100000m },
            new DashboardMetricDto { Title = "Expenses", Value = 80000m }
        };
        var casted = metrics.Cast<DashboardMetricDto>().ToList();
        casted.Should().HaveCount(2);
        casted[0].Title.Should().Be("Revenue");
    }
}
