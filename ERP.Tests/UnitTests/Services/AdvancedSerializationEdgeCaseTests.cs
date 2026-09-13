using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseAdvancedSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    [Fact]
    public void ApiResponse_Should_Handle_Special_Characters()
    {
        var response = ApiResponse<string>.Ok("Hello \"World\" & <test>");
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("Hello");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Unicode()
    {
        var response = ApiResponse<string>.Ok("日本語テスト");
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("日本語テスト");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Empty_List()
    {
        var response = ApiResponse<List<string>>.Ok(new List<string>());
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("[]");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Nested_Objects()
    {
        var nested = new Dictionary<string, List<int>>
        {
            ["key1"] = new List<int> { 1, 2, 3 },
            ["key2"] = new List<int> { 4, 5, 6 }
        };
        var response = ApiResponse<Dictionary<string, List<int>>>.Ok(nested);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("key1");
        json.Should().Contain("key2");
    }

    [Fact]
    public void ApiResponse_Should_Handle_DateTime_Values()
    {
        var response = ApiResponse<DateTime>.Ok(DateTime.UtcNow);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("data");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Decimal_Values()
    {
        var response = ApiResponse<decimal>.Ok(1234567.89m);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("1234567.89");
    }
}

public class PaginatedListAdvancedSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    [Fact]
    public void PaginatedList_Should_Handle_Large_Page_Numbers()
    {
        var paged = PaginatedList<string>.Create(new List<string> { "a" }, 1000000, 500000, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        json.Should().Contain("500000");
    }

    [Fact]
    public void PaginatedList_Should_Handle_Empty_Items()
    {
        var paged = PaginatedList<string>.Create(new List<string>(), 0, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        json.Should().Contain("items");
        json.Should().Contain("[]");
    }

    [Fact]
    public void PaginatedList_Should_Handle_Very_Long_Items()
    {
        var items = Enumerable.Range(1, 5).Select(i => new string('X', 1000)).ToList();
        var paged = PaginatedList<string>.Create(items, 5, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        json.Should().Contain("items");
    }
}

public class ChartDataAdvancedSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    [Fact]
    public void ChartData_Should_Handle_Empty_Labels()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string>(),
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Empty", Data = new List<decimal>() }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart, _options);
        json.Should().Contain("labels");
    }

    [Fact]
    public void ChartData_Should_Handle_Very_Large_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = Enumerable.Range(1, 1000).Select(i => $"Label{i}").ToList(),
            Datasets = Enumerable.Range(1, 10).Select(ds => new ChartDatasetDto
            {
                Label = $"Dataset{ds}",
                Data = Enumerable.Range(1, 1000).Select(d => (decimal)(d * ds)).ToList()
            }).ToList()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart, _options);
        json.Should().Contain("Dataset1");
        json.Should().Contain("Dataset10");
    }

    [Fact]
    public void ChartData_Should_Handle_Negative_Values()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Profit", Data = new List<decimal> { 5000, -2000 } }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart, _options);
        json.Should().Contain("-2000");
    }
}
