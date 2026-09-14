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

public class ApiResponseAdvancedStackTests
{
    [Fact]
    public void ApiResponse_Stack_Operations()
    {
        var stack = new Stack<ApiResponse<int>>();
        foreach (var i in Enumerable.Range(1, 5))
            stack.Push(ApiResponse<int>.Ok(i));
        stack.Count.Should().Be(5);
        stack.Pop().Data.Should().Be(5);
        stack.Peek().Data.Should().Be(4);
    }
}

public class PaginatedListAdvancedStackTests
{
    [Fact]
    public void PaginatedList_Stack_Operations()
    {
        var stack = new Stack<ProductListDto>();
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        foreach (var item in items)
            stack.Push(item);
        stack.Count.Should().Be(5);
        stack.Pop().SKU.Should().Be("SKU005");
    }
}

public class ImportErrorAdvancedStackTests
{
    [Fact]
    public void ImportError_Stack_Operations()
    {
        var stack = new Stack<ImportError>();
        foreach (var i in Enumerable.Range(1, 5))
            stack.Push(new ImportError { RowNumber = i * 10, Message = $"Error {i}" });
        stack.Count.Should().Be(5);
        stack.Pop().RowNumber.Should().Be(50);
    }
}

public class DashboardMetricAdvancedStackTests
{
    [Fact]
    public void DashboardMetric_Stack_Operations()
    {
        var stack = new Stack<DashboardMetricDto>();
        foreach (var i in Enumerable.Range(1, 5))
            stack.Push(new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m });
        stack.Count.Should().Be(5);
        stack.Pop().Title.Should().Be("Metric5");
    }
}
