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

public class ApiResponseAdvancedJsonTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    [Fact]
    public void ApiResponse_Should_Handle_Very_Large_Json()
    {
        var largeData = Enumerable.Range(1, 10000).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D5}",
            FirstName = $"First{i}",
            LastName = $"Last{i}",
            Email = $"user{i}@test.com",
            Department = "Engineering",
            Position = "Developer",
            HireDate = DateTime.UtcNow.AddYears(-i % 10),
            Status = "Active"
        }).ToList();
        var response = ApiResponse<List<EmployeeListDto>>.Ok(largeData);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("EMP00001");
        json.Should().Contain("EMP010000");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Unicode_In_Data()
    {
        var data = new Dictionary<string, string>
        {
            ["english"] = "Hello",
            ["japanese"] = "こんにちは",
            ["chinese"] = "你好",
            ["arabic"] = "مرحبا",
            ["emoji"] = "🌍"
        };
        var response = ApiResponse<Dictionary<string, string>>.Ok(data);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("こんにちは");
        json.Should().Contain("你好");
    }

    [Fact]
    public void ApiResponse_Should_Handle_Special_Characters_In_Data()
    {
        var data = new Dictionary<string, string>
        {
            ["html"] = "<div>Hello</div>",
            ["sql"] = "SELECT * FROM Users",
            ["json"] = "{\"key\": \"value\"}",
            ["xml"] = "<root><item/></root>"
        };
        var response = ApiResponse<Dictionary<string, string>>.Ok(data);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("<div>");
    }
}

public class PaginatedListAdvancedJsonTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    [Fact]
    public void PaginatedList_Should_Handle_Very_Large_Json()
    {
        var items = Enumerable.Range(1, 5000).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D5}",
            Name = $"Product {i}",
            UnitPrice = i * 1.5m,
            CostPrice = i * 0.75m,
            TotalStock = i * 10,
            ReorderLevel = 50,
            Category = i % 3 == 0 ? "Electronics" : i % 3 == 1 ? "Clothing" : "Food",
            Brand = $"Brand{i}",
            IsActive = true
        }).ToList();
        var paged = PaginatedList<ProductListDto>.Create(items, 5000, 1, 100);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        json.Should().Contain("SKU00001");
        json.Should().Contain("SKU00500");
    }

    [Fact]
    public void PaginatedList_Should_Handle_Special_Characters()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU-00{i}",
            Name = $"Product <{i}> & 'Item' \"Special\"",
            UnitPrice = i * 10m
        }).ToList();
        var paged = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        json.Should().Contain("Product");
    }
}

public class ChartDataAdvancedJsonTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    [Fact]
    public void ChartData_Should_Handle_Very_Large_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = Enumerable.Range(1, 500).Select(i => $"Label{i}").ToList(),
            Datasets = Enumerable.Range(1, 50).Select(ds => new ChartDatasetDto
            {
                Label = $"Dataset{ds}",
                Data = Enumerable.Range(1, 500).Select(d => (decimal)(d * ds * 1.5m)).ToList()
            }).ToList()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart, _options);
        json.Should().Contain("Dataset1");
        json.Should().Contain("Dataset50");
    }
}
