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

public class ApiResponseAdvancedPipelineTests
{
    [Fact]
    public void ApiResponse_Pipeline_Pattern()
    {
        var result = Enumerable.Range(1, 10)
            .Select(i => ApiResponse<int>.Ok(i))
            .Where(r => r.Data > 3)
            .Select(r => r.Data * 2)
            .OrderByDescending(x => x)
            .Take(3)
            .ToList();
        result.Should().HaveCount(3);
        result[0].Should().Be(20);
    }
}

public class PaginatedListAdvancedPipelineTests
{
    [Fact]
    public void PaginatedList_Pipeline_Pattern()
    {
        var items = Enumerable.Range(1, 50).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            Category = i % 3 == 0 ? "A" : i % 3 == 1 ? "B" : "C",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 50, 1, 50);
        var pipeline = result.Items
            .Where(p => p.Category == "A")
            .OrderByDescending(p => p.UnitPrice)
            .Take(5)
            .ToList();
        pipeline.Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedPipelineTests
{
    [Fact]
    public void ImportError_Pipeline_Pattern()
    {
        var pipeline = Enumerable.Range(1, 30)
            .Select(i => new ImportError { RowNumber = i, Column = i % 2 == 0 ? "Email" : "Phone", Message = $"Error {i}" })
            .Where(e => e.Column == "Email")
            .OrderBy(e => e.RowNumber)
            .GroupBy(e => e.RowNumber % 10 == 0 ? "Tens" : "Others")
            .ToList();
        pipeline.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedPipelineTests
{
    [Fact]
    public void DashboardMetric_Pipeline_Pattern()
    {
        var pipeline = Enumerable.Range(1, 20)
            .Select(i => new DashboardMetricDto { Title = $"M{i}", Value = i * 1000m, Color = i % 2 == 0 ? "g" : "r" })
            .Where(m => m.Color == "g")
            .GroupBy(m => m.Value > 10000m ? "High" : "Low")
            .Select(g => new { Key = g.Key, Count = g.Count() })
            .ToList();
        pipeline.Should().HaveCount(2);
    }
}
