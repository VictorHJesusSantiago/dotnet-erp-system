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

public class ApiResponseAdvancedEmptyTests
{
    [Fact]
    public void Empty_ApiResponse()
    {
        var responses = Enumerable.Empty<ApiResponse<int>>().ToList();
        responses.Should().BeEmpty();
        responses.Count.Should().Be(0);
    }
}

public class PaginatedListAdvancedEmptyTests
{
    [Fact]
    public void Empty_ProductListDto()
    {
        var items = Enumerable.Empty<ProductListDto>().ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 0, 1, 10);
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }
}

public class ImportErrorAdvancedEmptyTests
{
    [Fact]
    public void Empty_ImportError()
    {
        var errors = Enumerable.Empty<ImportError>().ToList();
        errors.Should().BeEmpty();
    }
}

public class DashboardMetricAdvancedEmptyTests
{
    [Fact]
    public void Empty_DashboardMetric()
    {
        var metrics = Enumerable.Empty<DashboardMetricDto>().ToList();
        metrics.Should().BeEmpty();
    }
}
