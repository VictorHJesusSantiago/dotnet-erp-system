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

public class ApiResponseAdvancedImmutableListTests
{
    [Fact]
    public void ApiResponse_ImmutableList()
    {
        var builder = System.Collections.Immutable.ImmutableList.CreateBuilder<ApiResponse<int>>();
        foreach (var i in Enumerable.Range(1, 5))
            builder.Add(ApiResponse<int>.Ok(i));
        var immutable = builder.ToImmutable();
        immutable.Count.Should().Be(5);
        immutable[0].Data.Should().Be(1);
    }
}

public class PaginatedListAdvancedImmutableListTests
{
    [Fact]
    public void PaginatedList_ImmutableList()
    {
        var builder = System.Collections.Immutable.ImmutableList.CreateBuilder<ProductListDto>();
        foreach (var i in Enumerable.Range(1, 5))
            builder.Add(new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m });
        var immutable = builder.ToImmutable();
        immutable.Count.Should().Be(5);
    }
}

public class ImportErrorAdvancedImmutableListTests
{
    [Fact]
    public void ImportError_ImmutableList()
    {
        var list = System.Collections.Immutable.ImmutableList.Create(
            new ImportError { RowNumber = 10, Message = "E1" },
            new ImportError { RowNumber = 20, Message = "E2" }
        );
        list.Count.Should().Be(2);
    }
}

public class DashboardMetricAdvancedImmutableListTests
{
    [Fact]
    public void DashboardMetric_ImmutableList()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"M{i}", Value = i * 1000m }).ToImmutableList();
        metrics.Count.Should().Be(5);
    }
}
