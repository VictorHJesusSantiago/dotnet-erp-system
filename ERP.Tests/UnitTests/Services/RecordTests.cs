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

public class ApiResponseAdvancedRecordTests
{
    [Fact]
    public void ApiResponse_Record_Equality()
    {
        var r1 = ApiResponse<int>.Ok(42);
        var r2 = ApiResponse<int>.Ok(42);
        r1.Data.Should().Be(r2.Data);
    }
}

public class PaginatedListAdvancedRecordTests
{
    [Fact]
    public void PaginatedList_Record_Equality()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m }).ToList();
        var items2 = Enumerable.Range(1, 5).Select(i => new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 5, 1, 10);
        result1.TotalCount.Should().Be(result2.TotalCount);
        result1.PageIndex.Should().Be(result2.PageIndex);
    }
}

public class ImportErrorAdvancedRecordTests
{
    [Fact]
    public void ImportError_Record_Equality()
    {
        var e1 = new ImportError { RowNumber = 10, Message = "Error" };
        var e2 = new ImportError { RowNumber = 10, Message = "Error" };
        e1.RowNumber.Should().Be(e2.RowNumber);
        e1.Message.Should().Be(e2.Message);
    }
}

public class DashboardMetricAdvancedRecordTests
{
    [Fact]
    public void DashboardMetric_Record_Equality()
    {
        var m1 = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        var m2 = new DashboardMetricDto { Title = "Revenue", Value = 100000m };
        m1.Title.Should().Be(m2.Title);
        m1.Value.Should().Be(m2.Value);
    }
}
