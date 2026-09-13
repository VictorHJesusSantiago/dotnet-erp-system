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

public class ApiResponseAdvancedOfTypeTests
{
    [Fact]
    public void OfType_ApiResponse()
    {
        var list = new List<object> { ApiResponse<int>.Ok(1), "string", ApiResponse<int>.Ok(2), 42 };
        var typed = list.OfType<ApiResponse<int>>().ToList();
        typed.Should().HaveCount(2);
    }
}

public class PaginatedListAdvancedOfTypeTests
{
    [Fact]
    public void OfType_PaginatedList()
    {
        var list = new List<object>
        {
            new ProductListDto { SKU = "SKU001", Name = "Product A", UnitPrice = 10m },
            "not a product",
            new ProductListDto { SKU = "SKU002", Name = "Product B", UnitPrice = 20m }
        };
        var typed = list.OfType<ProductListDto>().ToList();
        typed.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedOfTypeTests
{
    [Fact]
    public void OfType_ImportError()
    {
        var list = new List<object> { new ImportError { RowNumber = 1, Message = "Error" }, "text", 42 };
        var typed = list.OfType<ImportError>().ToList();
        typed.Should().HaveCount(1);
    }
}

public class DashboardMetricAdvancedOfTypeTests
{
    [Fact]
    public void OfType_DashboardMetric()
    {
        var list = new List<object> { new DashboardMetricDto { Title = "M1", Value = 100m }, "string", 42 };
        var typed = list.OfType<DashboardMetricDto>().ToList();
        typed.Should().HaveCount(1);
    }
}
