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

public class ApiResponseAdvancedStreamTests
{
    [Fact]
    public void ApiResponse_AsStream()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        using var stream = new System.IO.MemoryStream();
        var json = System.Text.Json.JsonSerializer.Serialize(responses);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        stream.Write(bytes, 0, bytes.Length);
        stream.Position = 0;
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<ApiResponse<int>>>(stream);
        deserialized.Should().HaveCount(5);
    }
}

public class PaginatedListAdvancedStreamTests
{
    [Fact]
    public void PaginatedList_AsStream()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var original = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        using var stream = new System.IO.MemoryStream();
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        stream.Write(bytes, 0, bytes.Length);
        stream.Position = 0;
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<PaginatedList<ProductListDto>>(stream);
        deserialized.Should().NotBeNull();
        deserialized!.Items.Should().HaveCount(5);
    }
}

public class ImportErrorAdvancedStreamTests
{
    [Fact]
    public void ImportError_AsStream()
    {
        var original = new ImportError { RowNumber = 10, Column = "Email", Message = "Invalid" };
        using var stream = new System.IO.MemoryStream();
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        stream.Write(bytes, 0, bytes.Length);
        stream.Position = 0;
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ImportError>(stream);
        deserialized.Should().NotBeNull();
        deserialized!.RowNumber.Should().Be(10);
    }
}

public class DashboardMetricAdvancedStreamTests
{
    [Fact]
    public void DashboardMetric_AsStream()
    {
        var original = new DashboardMetricDto { Title = "Revenue", Value = 100000m, Color = "green" };
        using var stream = new System.IO.MemoryStream();
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        stream.Write(bytes, 0, bytes.Length);
        stream.Position = 0;
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<DashboardMetricDto>(stream);
        deserialized.Should().NotBeNull();
        deserialized!.Title.Should().Be("Revenue");
    }
}
