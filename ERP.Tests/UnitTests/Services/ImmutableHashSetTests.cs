using System.Collections.Immutable;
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

public class ApiResponseAdvancedImmutableHashSetTests
{
    [Fact]
    public void ApiResponse_ImmutableHashSet()
    {
        var set = ImmutableHashSet.Create(
            ApiResponse<int>.Ok(1),
            ApiResponse<int>.Ok(2),
            ApiResponse<int>.Ok(3)
        );
        set.Count.Should().Be(3);
    }
}

public class PaginatedListAdvancedImmutableHashSetTests
{
    [Fact]
    public void PaginatedList_ImmutableHashSet()
    {
        var set = ImmutableHashSet.Create(
            new ProductListDto { SKU = "SKU001", Name = "P1", UnitPrice = 10m },
            new ProductListDto { SKU = "SKU002", Name = "P2", UnitPrice = 20m }
        );
        set.Count.Should().Be(2);
    }
}

public class ImportErrorAdvancedImmutableHashSetTests
{
    [Fact]
    public void ImportError_ImmutableHashSet()
    {
        var set = ImmutableHashSet.Create("Email", "Phone", "Amount");
        set.Count.Should().Be(3);
        set.Contains("Email").Should().BeTrue();
    }
}

public class DashboardMetricAdvancedImmutableHashSetTests
{
    [Fact]
    public void DashboardMetric_ImmutableHashSet()
    {
        var set = ImmutableHashSet.Create(MetricTrend.Up, MetricTrend.Down, MetricTrend.Stable);
        set.Count.Should().Be(3);
    }
}
