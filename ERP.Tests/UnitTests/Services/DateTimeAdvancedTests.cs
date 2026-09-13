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

public class ApiResponseAdvancedDateTimeTests
{
    [Fact]
    public void ApiResponse_DateTime_Filtering()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<DateTime>.Ok(DateTime.UtcNow.AddDays(-i))).ToList();
        var recent = responses.Where(r => r.Data > DateTime.UtcNow.AddDays(-5)).ToList();
        recent.Should().HaveCount(4);
    }

    [Fact]
    public void ApiResponse_DateTime_Sorting()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<DateTime>.Ok(new DateTime(2024, 1, i))).ToList();
        var sorted = responses.OrderBy(r => r.Data).ToList();
        sorted[0].Data.Should().Be(new DateTime(2024, 1, 1));
        sorted[4].Data.Should().Be(new DateTime(2024, 1, 5));
    }
}

public class PaginatedListAdvancedDateTimeTests
{
    [Fact]
    public void PaginatedList_DateTime_Range()
    {
        var items = Enumerable.Range(1, 30).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}",
            CreatedDate = new DateTime(2024, 1, 1).AddDays(i - 1), UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 30, 1, 10);
        var filtered = result.Items.Where(p => p.CreatedDate >= new DateTime(2024, 1, 15)).ToList();
        filtered.Should().HaveCount(16);
    }
}

public class ImportErrorAdvancedDateTimeTests
{
    [Fact]
    public void ImportError_DateTime_Grouping()
    {
        var errors = Enumerable.Range(1, 30).Select(i => new ImportError
        {
            RowNumber = i,
            Message = $"Error {i}",
            Timestamp = new DateTime(2024, 1, 1).AddDays(i - 1)
        }).ToList();
        var grouped = errors.GroupBy(e => e.Timestamp.Month).ToList();
        grouped.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedDateTimeTests
{
    [Fact]
    public void DashboardMetric_DateTime_Sorting()
    {
        var metrics = Enumerable.Range(1, 12).Select(i => new DashboardMetricDto
        {
            Title = $"Metric{i}",
            Value = i * 1000m,
            DateRecorded = new DateTime(2024, i, 1)
        }).ToList();
        var sorted = metrics.OrderBy(m => m.DateRecorded).ToList();
        sorted[0].Title.Should().Be("Metric1");
        sorted[11].Title.Should().Be("Metric12");
    }
}
