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

public class ApiResponseAdvancedSortedSetTests
{
    [Fact]
    public void ApiResponse_SortedSet_Operations()
    {
        var set = new SortedSet<ApiResponse<int>>();
        set.Add(ApiResponse<int>.Ok(5));
        set.Add(ApiResponse<int>.Ok(3));
        set.Add(ApiResponse<int>.Ok(1));
        set.Add(ApiResponse<int>.Ok(4));
        set.Count.Should().Be(4);
    }
}

public class PaginatedListAdvancedSortedSetTests
{
    [Fact]
    public void PaginatedList_SortedSet_Operations()
    {
        var set = new SortedSet<ProductListDto>(Comparer<ProductListDto>.Create((a, b) => a.UnitPrice.CompareTo(b.UnitPrice)));
        set.Add(new ProductListDto { SKU = "SKU003", Name = "P3", UnitPrice = 30m });
        set.Add(new ProductListDto { SKU = "SKU001", Name = "P1", UnitPrice = 10m });
        set.Add(new ProductListDto { SKU = "SKU002", Name = "P2", UnitPrice = 20m });
        set.Count.Should().Be(3);
        set.Min!.SKU.Should().Be("SKU001");
    }
}

public class ImportErrorAdvancedSortedSetTests
{
    [Fact]
    public void ImportError_SortedSet_Operations()
    {
        var set = new SortedSet<string> { "Email", "Phone", "Amount", "Address" };
        set.Count.Should().Be(4);
        set.Min.Should().Be("Address");
    }
}

public class DashboardMetricAdvancedSortedSetTests
{
    [Fact]
    public void DashboardMetric_SortedSet_Operations()
    {
        var set = new SortedSet<decimal> { 1000m, 5000m, 3000m, 2000m, 4000m };
        set.Count.Should().Be(5);
        set.Min.Should().Be(1000m);
        set.Max.Should().Be(5000m);
    }
}
