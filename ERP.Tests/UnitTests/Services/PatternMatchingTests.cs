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

public class ApiResponseAdvancedPatternMatchingTests
{
    [Fact]
    public void ApiResponse_Pattern_Matching()
    {
        object obj = ApiResponse<int>.Ok(42);
        if (obj is ApiResponse<int> response)
        {
            response.Data.Should().Be(42);
        }
        else
        {
            Assert.Fail("Pattern matching failed");
        }
    }

    [Fact]
    public void ApiResponse_Pattern_Matching_With_When()
    {
        var response = ApiResponse<int>.Ok(100);
        if (response is { Data: > 50 })
        {
            response.Data.Should().BeGreaterThan(50);
        }
        else
        {
            Assert.Fail("Pattern matching failed");
        }
    }
}

public class PaginatedListAdvancedPatternMatchingTests
{
    [Fact]
    public void PaginatedList_Pattern_Matching()
    {
        object obj = PaginatedList<ProductListDto>.Create(new List<ProductListDto> { new() { SKU = "SKU001" } }, 1, 1, 10);
        if (obj is PaginatedList<ProductListDto> result)
        {
            result.TotalCount.Should().Be(1);
        }
        else
        {
            Assert.Fail("Pattern matching failed");
        }
    }
}

public class ImportErrorAdvancedPatternMatchingTests
{
    [Fact]
    public void ImportError_Pattern_Matching()
    {
        object obj = new ImportError { RowNumber = 42, Message = "Test" };
        if (obj is ImportError error)
        {
            error.RowNumber.Should().Be(42);
        }
        else
        {
            Assert.Fail("Pattern matching failed");
        }
    }
}

public class DashboardMetricAdvancedPatternMatchingTests
{
    [Fact]
    public void DashboardMetric_Pattern_Matching()
    {
        object obj = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        if (obj is DashboardMetricDto metric && metric.Value > 50000m)
        {
            metric.Title.Should().Be("Revenue");
        }
        else
        {
            Assert.Fail("Pattern matching failed");
        }
    }
}
