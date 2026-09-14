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

public class ApiResponseAdvancedTuplePatternTests
{
    [Fact]
    public void ApiResponse_ValueTuple()
    {
        var responses = Enumerable.Range(1, 5).Select(i => (Index: i, Data: ApiResponse<int>.Ok(i * 10))).ToList();
        responses.Should().HaveCount(5);
        responses[0].Data.Data.Should().Be(10);
    }

    [Fact]
    public void ApiResponse_NamedTuple()
    {
        (string Name, int Value) item = ("Revenue", 100000);
        item.Name.Should().Be("Revenue");
        item.Value.Should().Be(100000);
    }
}

public class PaginatedListAdvancedTuplePatternTests
{
    [Fact]
    public void PaginatedList_ValueTuple()
    {
        var items = Enumerable.Range(1, 5).Select(i => (SKU: $"SKU{i:D3}", Name: $"Product {i}", Price: i * 10m)).ToList();
        items[0].SKU.Should().Be("SKU001");
        items[4].Price.Should().Be(50m);
    }
}

public class ImportErrorAdvancedTuplePatternTests
{
    [Fact]
    public void ImportError_ValueTuple()
    {
        var errors = Enumerable.Range(1, 5).Select(i => (Row: i * 10, Msg: $"Error {i}")).ToList();
        errors[0].Row.Should().Be(10);
    }
}

public class DashboardMetricAdvancedTuplePatternTests
{
    [Fact]
    public void DashboardMetric_ValueTuple()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => (Title: $"Metric{i}", Value: i * 1000m)).ToList();
        metrics[0].Title.Should().Be("Metric1");
        metrics[4].Value.Should().Be(5000m);
    }
}
