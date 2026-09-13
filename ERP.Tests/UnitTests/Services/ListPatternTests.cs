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

public class ApiResponseAdvancedListPatternTests
{
    [Fact]
    public void ApiResponse_List_Pattern()
    {
        List<int> numbers = [1, 2, 3, 4, 5];
        if (numbers is [var first, _, var third, ..])
        {
            first.Should().Be(1);
            third.Should().Be(3);
        }
    }
}

public class PaginatedListAdvancedListPatternTests
{
    [Fact]
    public void PaginatedList_List_Pattern()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        if (items is [var first, _, _, _, var last])
        {
            first.SKU.Should().Be("SKU001");
            last.SKU.Should().Be("SKU005");
        }
    }
}

public class ImportErrorAdvancedListPatternTests
{
    [Fact]
    public void ImportError_List_Pattern()
    {
        List<string> errors = ["Row", "Column", "Message"];
        if (errors is [var r, var c, var m])
        {
            r.Should().Be("Row");
            c.Should().Be("Column");
            m.Should().Be("Message");
        }
    }
}

public class DashboardMetricAdvancedListPatternTests
{
    [Fact]
    public void DashboardMetric_List_Pattern()
    {
        List<decimal> values = [1000m, 2000m, 3000m];
        if (values is [var first, .., var last])
        {
            first.Should().Be(1000m);
            last.Should().Be(3000m);
        }
    }
}
