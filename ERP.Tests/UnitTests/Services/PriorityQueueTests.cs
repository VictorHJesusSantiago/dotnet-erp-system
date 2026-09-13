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

public class ApiResponseAdvancedPriorityQueueTests
{
    [Fact]
    public void ApiResponse_PriorityQueue()
    {
        var queue = new PriorityQueue<ApiResponse<int>, int>();
        queue.Enqueue(ApiResponse<int>.Ok(1), 1);
        queue.Enqueue(ApiResponse<int>.Ok(5), 5);
        queue.Enqueue(ApiResponse<int>.Ok(3), 3);
        queue.TryDequeue(out var result, out var priority).Should().BeTrue();
        priority.Should().Be(1);
    }
}

public class PaginatedListAdvancedPriorityQueueTests
{
    [Fact]
    public void PaginatedList_PriorityQueue()
    {
        var queue = new PriorityQueue<string, int>();
        queue.Enqueue("Low", 3);
        queue.Enqueue("High", 1);
        queue.Enqueue("Medium", 2);
        queue.TryDequeue(out var result, out _).Should().BeTrue();
        result.Should().Be("High");
    }
}

public class ImportErrorAdvancedPriorityQueueTests
{
    [Fact]
    public void ImportError_PriorityQueue()
    {
        var queue = new PriorityQueue<ImportError, int>();
        queue.Enqueue(new ImportError { RowNumber = 50, Message = "Low" }, 3);
        queue.Enqueue(new ImportError { RowNumber = 10, Message = "High" }, 1);
        queue.TryDequeue(out var error, out var priority).Should().BeTrue();
        error.Message.Should().Be("High");
        priority.Should().Be(1);
    }
}

public class DashboardMetricAdvancedPriorityQueueTests
{
    [Fact]
    public void DashboardMetric_PriorityQueue()
    {
        var queue = new PriorityQueue<DashboardMetricDto, decimal>();
        queue.Enqueue(new DashboardMetricDto { Title = "Low", Value = 1000m }, 1000m);
        queue.Enqueue(new DashboardMetricDto { Title = "High", Value = 10000m }, 10000m);
        queue.TryDequeue(out var metric, out _).Should().BeTrue();
        metric!.Title.Should().Be("High");
    }
}
