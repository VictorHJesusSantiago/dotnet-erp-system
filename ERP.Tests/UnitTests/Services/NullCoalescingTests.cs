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

public class ApiResponseAdvancedNullCoalescingTests
{
    [Fact]
    public void ApiResponse_NullCoalescing()
    {
        ApiResponse<int>? response = null;
        var value = response?.Data ?? -1;
        value.Should().Be(-1);
    }

    [Fact]
    public void ApiResponse_NullCoalescingAssignment()
    {
        ApiResponse<int>? response = null;
        response ??= ApiResponse<int>.Ok(42);
        response.Data.Should().Be(42);
    }
}

public class PaginatedListAdvancedNullCoalescingTests
{
    [Fact]
    public void PaginatedList_NullCoalescing()
    {
        var items = new List<ProductListDto>();
        var result = PaginatedList<ProductListDto>.Create(items, 0, 1, 10);
        var count = result?.Items?.Count ?? 0;
        count.Should().Be(0);
    }
}

public class ImportErrorAdvancedNullCoalescingTests
{
    [Fact]
    public void ImportError_NullCoalescing()
    {
        ImportError? error = null;
        var message = error?.Message ?? "No error";
        message.Should().Be("No error");
    }
}

public class DashboardMetricAdvancedNullCoalescingTests
{
    [Fact]
    public void DashboardMetric_NullCoalescing()
    {
        DashboardMetricDto? metric = null;
        var value = metric?.Value ?? 0m;
        value.Should().Be(0m);
    }
}
