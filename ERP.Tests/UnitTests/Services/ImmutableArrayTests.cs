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

public class ApiResponseAdvancedImmutableArrayTests
{
    [Fact]
    public void ApiResponse_ImmutableArray()
    {
        var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<ApiResponse<int>>();
        foreach (var i in Enumerable.Range(1, 5))
            builder.Add(ApiResponse<int>.Ok(i));
        var immutable = builder.ToImmutable();
        immutable.Length.Should().Be(5);
        immutable[0].Data.Should().Be(1);
    }
}

public class PaginatedListAdvancedImmutableArrayTests
{
    [Fact]
    public void PaginatedList_ImmutableArray()
    {
        var builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<ProductListDto>();
        foreach (var i in Enumerable.Range(1, 5))
            builder.Add(new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m });
        var immutable = builder.ToImmutable();
        immutable.Length.Should().Be(5);
    }
}

public class ImportErrorAdvancedImmutableArrayTests
{
    [Fact]
    public void ImportError_ImmutableArray()
    {
        var immutable = System.Collections.Immutable.ImmutableArray.Create(
            new ImportError { RowNumber = 10, Message = "E1" },
            new ImportError { RowNumber = 20, Message = "E2" }
        );
        immutable.Length.Should().Be(2);
    }
}

public class DashboardMetricAdvancedImmutableArrayTests
{
    [Fact]
    public void DashboardMetric_ImmutableArray()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"M{i}", Value = i * 1000m }).ToImmutableArray();
        metrics.Length.Should().Be(5);
        metrics[0].Value.Should().Be(1000m);
    }
}
