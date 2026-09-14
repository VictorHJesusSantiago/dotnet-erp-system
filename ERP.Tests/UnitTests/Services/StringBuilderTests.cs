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

public class ApiResponseAdvancedStringBuilderTests
{
    [Fact]
    public void ApiResponse_StringBuilder()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var sb = new System.Text.StringBuilder();
        foreach (var r in responses)
        {
            sb.Append(r.Data);
            sb.Append(',');
        }
        var result = sb.ToString().TrimEnd(',');
        result.Should().Be("1,2,3,4,5");
    }

    [Fact]
    public void ApiResponse_StringBuilder_AppendLine()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<string>.Ok($"Item {i}")).ToList();
        var sb = new System.Text.StringBuilder();
        foreach (var r in responses)
            sb.AppendLine(r.Data);
        var lines = sb.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        lines.Should().HaveCount(5);
    }
}

public class PaginatedListAdvancedStringBuilderTests
{
    [Fact]
    public void PaginatedList_StringBuilder()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var sb = new System.Text.StringBuilder();
        foreach (var item in result.Items)
            sb.AppendLine($"{item.SKU}: {item.Name}");
        var lines = sb.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        lines.Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedStringBuilderTests
{
    [Fact]
    public void ImportError_StringBuilder()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Import Errors:");
        foreach (var e in errors)
            sb.AppendLine($"  Row {e.RowNumber}: {e.Message}");
        var result = sb.ToString();
        result.Should().Contain("Import Errors:");
        result.Should().Contain("Row 10");
    }
}

public class DashboardMetricAdvancedStringBuilderTests
{
    [Fact]
    public void DashboardMetric_StringBuilder()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var sb = new System.Text.StringBuilder();
        sb.Append("Metrics: ");
        sb.Append(string.Join(", ", metrics.Select(m => $"{m.Title}={m.Value}")));
        var result = sb.ToString();
        result.Should().Contain("Metric1=1000");
    }
}
