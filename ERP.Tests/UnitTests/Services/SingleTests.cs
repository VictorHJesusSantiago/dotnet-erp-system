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

public class ApiResponseAdvancedSingleTests
{
    [Fact]
    public void Single_ApiResponse()
    {
        var responses = new List<ApiResponse<int>> { ApiResponse<int>.Ok(42) };
        var single = responses.Single();
        single.Data.Should().Be(42);
    }

    [Fact]
    public void Single_ApiResponse_With_Predicate()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var single = responses.Single(r => r.Data == 3);
        single.Data.Should().Be(3);
    }

    [Fact]
    public void SingleOrDefault_ApiResponse()
    {
        var responses = new List<ApiResponse<int>>();
        var single = responses.SingleOrDefault();
        single.Should().BeNull();
    }
}

public class PaginatedListAdvancedSingleTests
{
    [Fact]
    public void Single_PaginatedList_Item()
    {
        var items = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", UnitPrice = 10m }
        };
        var result = PaginatedList<ProductListDto>.Create(items, 1, 1, 10);
        var single = result.Items.Single();
        single.SKU.Should().Be("SKU001");
    }

    [Fact]
    public void SingleOrDefault_PaginatedList_Item()
    {
        var items = new List<ProductListDto>();
        var result = PaginatedList<ProductListDto>.Create(items, 0, 1, 10);
        var single = result.Items.SingleOrDefault();
        single.Should().BeNull();
    }
}

public class ImportErrorAdvancedSingleTests
{
    [Fact]
    public void Single_ImportError()
    {
        var errors = new List<ImportError> { new() { RowNumber = 1, Message = "Error 1" } };
        var single = errors.Single();
        single.RowNumber.Should().Be(1);
    }

    [Fact]
    public void SingleOrDefault_ImportError()
    {
        var errors = new List<ImportError>();
        var single = errors.SingleOrDefault();
        single.Should().BeNull();
    }
}

public class DashboardMetricAdvancedSingleTests
{
    [Fact]
    public void Single_DashboardMetric()
    {
        var metrics = new List<DashboardMetricDto> { new() { Title = "Revenue", Value = 100000m } };
        var single = metrics.Single();
        single.Title.Should().Be("Revenue");
    }

    [Fact]
    public void SingleOrDefault_DashboardMetric()
    {
        var metrics = new List<DashboardMetricDto>();
        var single = metrics.SingleOrDefault();
        single.Should().BeNull();
    }
}
