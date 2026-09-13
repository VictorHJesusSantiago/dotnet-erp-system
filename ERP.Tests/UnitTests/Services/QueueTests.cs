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

public class ApiResponseAdvancedQueueTests
{
    [Fact]
    public void ApiResponse_Queue_Operations()
    {
        var queue = new Queue<ApiResponse<int>>();
        foreach (var i in Enumerable.Range(1, 5))
            queue.Enqueue(ApiResponse<int>.Ok(i));
        queue.Count.Should().Be(5);
        queue.Dequeue().Data.Should().Be(1);
        queue.Peek().Data.Should().Be(2);
    }
}

public class PaginatedListAdvancedQueueTests
{
    [Fact]
    public void PaginatedList_Queue_Operations()
    {
        var queue = new Queue<ProductListDto>();
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        foreach (var item in items)
            queue.Enqueue(item);
        queue.Count.Should().Be(5);
        queue.Dequeue().SKU.Should().Be("SKU001");
    }
}

public class ImportErrorAdvancedQueueTests
{
    [Fact]
    public void ImportError_Queue_Operations()
    {
        var queue = new Queue<ImportError>();
        foreach (var i in Enumerable.Range(1, 5))
            queue.Enqueue(new ImportError { RowNumber = i * 10, Message = $"Error {i}" });
        queue.Count.Should().Be(5);
        queue.Dequeue().RowNumber.Should().Be(10);
    }
}

public class DashboardMetricAdvancedQueueTests
{
    [Fact]
    public void DashboardMetric_Queue_Operations()
    {
        var queue = new Queue<DashboardMetricDto>();
        foreach (var i in Enumerable.Range(1, 5))
            queue.Enqueue(new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m });
        queue.Count.Should().Be(5);
        queue.Dequeue().Title.Should().Be("Metric1");
    }
}
