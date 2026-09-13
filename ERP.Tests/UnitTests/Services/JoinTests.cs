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

public class ApiResponseAdvancedJoinTests
{
    [Fact]
    public void ApiResponse_Join()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var labels = Enumerable.Range(1, 5).Select(i => new { Id = i, Label = $"Label {i}" }).ToList();
        var joined = responses.Join(labels, r => r.Data, l => l.Id, (r, l) => new { r.Data, l.Label }).ToList();
        joined.Should().HaveCount(5);
        joined[0].Label.Should().Be("Label 1");
    }
}

public class PaginatedListAdvancedJoinTests
{
    [Fact]
    public void PaginatedList_Join()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var categories = Enumerable.Range(1, 5).Select(i => new { Id = i, Name = $"Category {i}" }).ToList();
        var joined = result.Items.Join(categories, p => int.Parse(p.SKU.Substring(3)), c => c.Id, (p, c) => new { p.Name, c.Name }).ToList();
        joined.Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedJoinTests
{
    [Fact]
    public void ImportError_Join()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Column = $"Col{i % 3}", Message = $"Error {i}" }).ToList();
        var severities = new[] { new { Column = "Col0", Severity = "High" }, new { Column = "Col1", Severity = "Medium" }, new { Column = "Col2", Severity = "Low" } };
        var joined = errors.Join(severities, e => e.Column, s => s.Column, (e, s) => new { e.Message, s.Severity }).ToList();
        joined.Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedJoinTests
{
    [Fact]
    public void DashboardMetric_Join()
    {
        var metrics = Enumerable.Range(1, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m, Color = $"color{i}" }).ToList();
        var thresholds = Enumerable.Range(1, 3).Select(i => new { Color = $"color{i}", Threshold = i * 500m }).ToList();
        var joined = metrics.Join(thresholds, m => m.Color, t => t.Color, (m, t) => new { m.Title, ExceedsThreshold = m.Value > t.Threshold }).ToList();
        joined.Should().HaveCount(3);
        joined.All(j => j.ExceedsThreshold).Should().BeTrue();
    }
}
