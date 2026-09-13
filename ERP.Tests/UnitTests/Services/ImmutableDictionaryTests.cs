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

public class ApiResponseAdvancedImmutableDictionaryTests
{
    [Fact]
    public void ApiResponse_ImmutableDictionary()
    {
        var builder = ImmutableDictionary.CreateBuilder<int, ApiResponse<int>>();
        foreach (var i in Enumerable.Range(1, 5))
            builder.Add(i, ApiResponse<int>.Ok(i));
        var immutable = builder.ToImmutable();
        immutable.Count.Should().Be(5);
        immutable[3].Data.Should().Be(3);
    }
}

public class PaginatedListAdvancedImmutableDictionaryTests
{
    [Fact]
    public void PaginatedList_ImmutableDictionary()
    {
        var builder = ImmutableDictionary.CreateBuilder<string, ProductListDto>();
        foreach (var i in Enumerable.Range(1, 5))
            builder.Add($"SKU{i:D3}", new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m });
        var immutable = builder.ToImmutable();
        immutable.Count.Should().Be(5);
    }
}

public class ImportErrorAdvancedImmutableDictionaryTests
{
    [Fact]
    public void ImportError_ImmutableDictionary()
    {
        var dict = ImmutableDictionary<int, ImportError>.Empty
            .Add(1, new ImportError { RowNumber = 10, Message = "E1" })
            .Add(2, new ImportError { RowNumber = 20, Message = "E2" });
        dict.Count.Should().Be(2);
    }
}

public class DashboardMetricAdvancedImmutableDictionaryTests
{
    [Fact]
    public void DashboardMetric_ImmutableDictionary()
    {
        var dict = ImmutableDictionary<string, DashboardMetricDto>.Empty
            .Add("M1", new DashboardMetricDto { Title = "M1", Value = 1000m })
            .Add("M2", new DashboardMetricDto { Title = "M2", Value = 2000m });
        dict.Count.Should().Be(2);
    }
}
