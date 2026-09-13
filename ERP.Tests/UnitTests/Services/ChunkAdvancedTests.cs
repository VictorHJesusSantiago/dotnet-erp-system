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

public class ApiResponseAdvancedChunkTests
{
    [Fact]
    public void Chunk_ApiResponse()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var chunks = responses.Chunk(3).ToList();
        chunks.Should().HaveCount(4);
        chunks[0].Should().HaveCount(3);
        chunks[3].Should().HaveCount(1);
    }
}

public class PaginatedListAdvancedChunkTests
{
    [Fact]
    public void Chunk_PaginatedList()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var chunks = result.Items.Chunk(4).ToList();
        chunks.Should().HaveCount(3);
        chunks[0].Should().HaveCount(4);
        chunks[2].Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedChunkTests
{
    [Fact]
    public void Chunk_ImportError()
    {
        var errors = Enumerable.Range(1, 10).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var chunks = errors.Chunk(5).ToList();
        chunks.Should().HaveCount(2);
        chunks[0].Should().HaveCount(5);
    }
}

public class DashboardMetricAdvancedChunkTests
{
    [Fact]
    public void Chunk_DashboardMetric()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var chunks = metrics.Chunk(3).ToList();
        chunks.Should().HaveCount(4);
        chunks[0].Should().HaveCount(3);
        chunks[3].Should().HaveCount(1);
    }
}
