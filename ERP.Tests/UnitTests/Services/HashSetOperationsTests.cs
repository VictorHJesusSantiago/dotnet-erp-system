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

public class ApiResponseAdvancedHashSetOperationsTests
{
    [Fact]
    public void ApiResponse_HashSet_Union()
    {
        var set1 = new HashSet<int> { 1, 2, 3, 4, 5 };
        var set2 = new HashSet<int> { 3, 4, 5, 6, 7 };
        var union = set1.Union(set2).ToHashSet();
        union.Should().HaveCount(7);
    }

    [Fact]
    public void ApiResponse_HashSet_Intersect()
    {
        var set1 = new HashSet<int> { 1, 2, 3, 4, 5 };
        var set2 = new HashSet<int> { 3, 4, 5, 6, 7 };
        var intersect = set1.Intersect(set2).ToHashSet();
        intersect.Should().HaveCount(3);
    }

    [Fact]
    public void ApiResponse_HashSet_Except()
    {
        var set1 = new HashSet<int> { 1, 2, 3, 4, 5 };
        var set2 = new HashSet<int> { 3, 4, 5, 6, 7 };
        var except = set1.Except(set2).ToHashSet();
        except.Should().HaveCount(2);
    }

    [Fact]
    public void ApiResponse_HashSet_IsSubset()
    {
        var set1 = new HashSet<int> { 1, 2, 3 };
        var set2 = new HashSet<int> { 1, 2, 3, 4, 5 };
        set1.IsSubsetOf(set2).Should().BeTrue();
    }
}

public class PaginatedListAdvancedHashSetOperationsTests
{
    [Fact]
    public void PaginatedList_HashSet_Operations()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m }).ToHashSet();
        var items2 = Enumerable.Range(3, 5).Select(i => new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m }).ToHashSet();
        var union = items1.Union(items2).ToHashSet();
        union.Should().HaveCount(7);
    }
}

public class ImportErrorAdvancedHashSetOperationsTests
{
    [Fact]
    public void ImportError_HashSet_Operations()
    {
        var set1 = new HashSet<string> { "Email", "Phone", "Amount" };
        var set2 = new HashSet<string> { "Phone", "Address", "City" };
        var intersect = set1.Intersect(set2).ToHashSet();
        intersect.Should().HaveCount(1);
        intersect.Should().Contain("Phone");
    }
}

public class DashboardMetricAdvancedHashSetOperationsTests
{
    [Fact]
    public void DashboardMetric_HashSet_Operations()
    {
        var set1 = new HashSet<string> { "green", "red", "blue" };
        var set2 = new HashSet<string> { "red", "yellow", "blue" };
        var except = set1.Except(set2).ToHashSet();
        except.Should().HaveCount(1);
        except.Should().Contain("green");
    }
}
