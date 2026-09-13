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

public class ApiResponseAdvancedLinkedListTests
{
    [Fact]
    public void ApiResponse_LinkedList_Operations()
    {
        var list = new LinkedList<ApiResponse<int>>();
        list.AddLast(ApiResponse<int>.Ok(1));
        list.AddLast(ApiResponse<int>.Ok(2));
        list.AddFirst(ApiResponse<int>.Ok(0));
        list.Count.Should().Be(3);
        list.First!.Value.Data.Should().Be(0);
        list.Last!.Value.Data.Should().Be(2);
    }
}

public class PaginatedListAdvancedLinkedListTests
{
    [Fact]
    public void PaginatedList_LinkedList_Operations()
    {
        var list = new LinkedList<ProductListDto>();
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        foreach (var item in items)
            list.AddLast(item);
        list.Count.Should().Be(5);
        list.First!.Value.SKU.Should().Be("SKU001");
    }
}

public class ImportErrorAdvancedLinkedListTests
{
    [Fact]
    public void ImportError_LinkedList_Operations()
    {
        var list = new LinkedList<ImportError>();
        list.AddLast(new ImportError { RowNumber = 10, Message = "Error 1" });
        list.AddLast(new ImportError { RowNumber = 20, Message = "Error 2" });
        list.AddFirst(new ImportError { RowNumber = 5, Message = "Error 0" });
        list.Count.Should().Be(3);
        list.First!.Value.RowNumber.Should().Be(5);
    }
}

public class DashboardMetricAdvancedLinkedListTests
{
    [Fact]
    public void DashboardMetric_LinkedList_Operations()
    {
        var list = new LinkedList<DashboardMetricDto>();
        list.AddLast(new DashboardMetricDto { Title = "M1", Value = 1000m });
        list.AddLast(new DashboardMetricDto { Title = "M2", Value = 2000m });
        list.AddFirst(new DashboardMetricDto { Title = "M0", Value = 0m });
        list.Count.Should().Be(3);
        list.First!.Value.Title.Should().Be("M0");
    }
}
