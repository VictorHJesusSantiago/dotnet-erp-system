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

public class ApiResponseAdvancedZipTests
{
    [Fact]
    public void Zip_ApiResponse()
    {
        var keys = Enumerable.Range(1, 5).Select(i => $"Key{i}").ToList();
        var values = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var zipped = keys.Zip(values, (k, v) => new { Key = k, Value = v.Data }).ToList();
        zipped.Should().HaveCount(5);
        zipped[2].Key.Should().Be("Key3");
        zipped[2].Value.Should().Be(3);
    }
}

public class PaginatedListAdvancedZipTests
{
    [Fact]
    public void Zip_PaginatedList()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var quantities = Enumerable.Range(1, 5).ToList();
        var zipped = result.Items.Zip(quantities, (p, q) => new { p.SKU, Total = p.UnitPrice * q }).ToList();
        zipped.Should().HaveCount(5);
        zipped[0].Total.Should().Be(10m);
        zipped[4].Total.Should().Be(250m);
    }
}

public class ImportErrorAdvancedZipTests
{
    [Fact]
    public void Zip_ImportError()
    {
        var errors = Enumerable.Range(1, 3).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var severities = new[] { "Low", "Medium", "High" };
        var zipped = errors.Zip(severities, (e, s) => new { e.RowNumber, Severity = s }).ToList();
        zipped.Should().HaveCount(3);
        zipped[0].Severity.Should().Be("Low");
        zipped[2].Severity.Should().Be("High");
    }
}

public class DashboardMetricAdvancedZipTests
{
    [Fact]
    public void Zip_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var targets = new[] { 10000m, 20000m, 30000m };
        var zipped = metrics.Zip(targets, (m, t) => new { m.Title, Target = t, Achievement = m.Value / t * 100 }).ToList();
        zipped.Should().HaveCount(3);
        zipped[0].Achievement.Should().Be(10m);
    }
}
