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

public class ApiResponseAdvancedChunkTestsFromChunkTests
{
    [Fact]
    public void Chunk_ApiResponses()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var chunks = responses.Chunk(3).ToList();
        chunks.Should().HaveCount(4);
        chunks[0].Should().HaveCount(3);
        chunks[3].Should().HaveCount(1);
    }
}

public class PaginatedListAdvancedChunkTestsFromChunkTests
{
    [Fact]
    public void Chunk_PaginatedList_Items()
    {
        var items = Enumerable.Range(1, 20).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        var chunks = result.Items.Chunk(5).ToList();
        chunks.Should().HaveCount(2);
        chunks[0].Should().HaveCount(5);
        chunks[1].Should().HaveCount(5);
    }
}

public class ChartDataAdvancedChunkTests
{
    [Fact]
    public void Chunk_ChartData_Labels()
    {
        var chart = new ChartDataDto
        {
            Labels = Enumerable.Range(1, 20).Select(i => $"Label{i}").ToList(),
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Data", Data = Enumerable.Range(1, 20).Select(i => (decimal)i).ToList() }
            }
        };
        var chunks = chart.Labels.Chunk(5).ToList();
        chunks.Should().HaveCount(4);
        chunks[0].Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedChunkTestsFromChunkTests
{
    [Fact]
    public void Chunk_ImportErrors()
    {
        var errors = Enumerable.Range(1, 15).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        var chunks = errors.Chunk(5).ToList();
        chunks.Should().HaveCount(3);
        chunks[0].Should().HaveCount(5);
        chunks[2].Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedChunkTestsFromChunkTests
{
    [Fact]
    public void Chunk_DashboardMetrics()
    {
        var metrics = Enumerable.Range(1, 12).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var chunks = metrics.Chunk(4).ToList();
        chunks.Should().HaveCount(3);
        chunks[0].Should().HaveCount(4);
    }
}
