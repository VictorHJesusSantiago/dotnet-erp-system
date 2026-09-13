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

public class ApiResponseAdvancedOrderedListTests
{
    [Fact]
    public void ApiResponse_OrderedDictionary()
    {
        var dict = new System.Collections.Specialized.OrderedDictionary();
        for (int i = 1; i <= 5; i++)
            dict.Add(i, ApiResponse<int>.Ok(i));
        dict.Count.Should().Be(5);
    }
}

public class PaginatedListAdvancedOrderedListTests
{
    [Fact]
    public void PaginatedList_OrderedDictionary()
    {
        var dict = new System.Collections.Specialized.OrderedDictionary();
        for (int i = 1; i <= 5; i++)
            dict.Add($"SKU{i:D3}", new ProductListDto { SKU = $"SKU{i:D3}", Name = $"P{i}", UnitPrice = i * 10m });
        dict.Count.Should().Be(5);
    }
}

public class ImportErrorAdvancedOrderedListTests
{
    [Fact]
    public void ImportError_OrderedDictionary()
    {
        var dict = new System.Collections.Specialized.OrderedDictionary();
        dict.Add("First", new ImportError { RowNumber = 10, Message = "Error 1" });
        dict.Add("Second", new ImportError { RowNumber = 20, Message = "Error 2" });
        dict.Count.Should().Be(2);
    }
}

public class DashboardMetricAdvancedOrderedListTests
{
    [Fact]
    public void DashboardMetric_OrderedDictionary()
    {
        var dict = new System.Collections.Specialized.OrderedDictionary();
        dict.Add("M1", new DashboardMetricDto { Title = "M1", Value = 1000m });
        dict.Add("M2", new DashboardMetricDto { Title = "M2", Value = 2000m });
        dict.Count.Should().Be(2);
    }
}
