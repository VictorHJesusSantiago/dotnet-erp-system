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

public class ApiResponseAdvancedStaticAbstractTests
{
    [Fact]
    public void ApiResponse_Static_Abstract()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var sum = responses.Aggregate(0, (acc, r) => acc + r.Data);
        sum.Should().Be(15);
    }
}

public class PaginatedListAdvancedStaticAbstractTests
{
    [Fact]
    public void PaginatedList_Static_Abstract()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items.Should().HaveCount(10);
    }
}

public class ImportErrorAdvancedStaticAbstractTests
{
    [Fact]
    public void ImportError_Static_Abstract()
    {
        var errors = Enumerable.Range(1, 10).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var sum = errors.Aggregate(0, (acc, e) => acc + e.RowNumber);
        sum.Should().Be(550);
    }
}

public class DashboardMetricAdvancedStaticAbstractTests
{
    [Fact]
    public void DashboardMetric_Static_Abstract()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var total = metrics.Aggregate(0m, (acc, m) => acc + m.Value);
        total.Should().Be(55000m);
    }
}
