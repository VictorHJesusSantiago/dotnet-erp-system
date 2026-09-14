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

public class ApiResponseAdvancedTupleTests
{
    [Fact]
    public void ApiResponse_Tuple_Projection()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var tuples = responses.Select(r => (r.Data, r.Data * 10, $"Item_{r.Data}")).ToList();
        tuples.Should().HaveCount(5);
        tuples[0].Item1.Should().Be(1);
        tuples[0].Item2.Should().Be(10);
    }
}

public class PaginatedListAdvancedTupleTests
{
    [Fact]
    public void PaginatedList_Tuple_Projection()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var tuples = result.Items.Select(p => (p.SKU, p.UnitPrice)).ToList();
        tuples.Should().HaveCount(10);
        tuples[0].SKU.Should().Be("SKU001");
        tuples[0].UnitPrice.Should().Be(10m);
    }
}

public class ImportErrorAdvancedTupleTests
{
    [Fact]
    public void ImportError_Tuple_Projection()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var tuples = errors.Select(e => (e.RowNumber, e.Message)).ToList();
        tuples.Should().HaveCount(5);
        tuples[0].RowNumber.Should().Be(10);
    }
}

public class DashboardMetricAdvancedTupleTests
{
    [Fact]
    public void DashboardMetric_Tuple_Projection()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var tuples = metrics.Select(m => (m.Title, m.Value)).ToList();
        tuples.Should().HaveCount(5);
        tuples[0].Title.Should().Be("Metric1");
        tuples[0].Value.Should().Be(1000m);
    }
}
