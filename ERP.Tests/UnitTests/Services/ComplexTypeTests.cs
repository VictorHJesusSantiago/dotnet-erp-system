using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOS.CRM;
using ERP.Application.DTOs.Manufacturing;
using ERP.Application.DTOS.SupplyChain;
using ERP.Application.DTOS.DocumentManagement;
using ERP.Application.DTOs.Reporting;
using ERP.Application.DTOs.UserManagement;
using ERP.Application.DTOs.Settings;
using ERP.Application.DTOs.Email;
using ERP.Application.DTOs.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseComplexTypeTests
{
    [Fact]
    public void ApiResponse_With_Dictionary_Should_Serialize()
    {
        var data = new Dictionary<string, object>
        {
            ["name"] = "John",
            ["age"] = 30,
            ["active"] = true
        };
        var response = ApiResponse<Dictionary<string, object>>.Ok(data);
        var json = System.Text.Json.JsonSerializer.Serialize(response);
        json.Should().Contain("name");
        json.Should().Contain("John");
    }

    [Fact]
    public void ApiResponse_With_Tuple_Should_Serialize()
    {
        var data = Tuple.Create("Item", 42, 99.99m);
        var response = ApiResponse<Tuple<string, int, decimal>>.Ok(data);
        var json = System.Text.Json.JsonSerializer.Serialize(response);
        json.Should().Contain("Item");
    }

    [Fact]
    public void ApiResponse_With_Complex_Object_Should_Serialize()
    {
        var data = new EmployeeDetailDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            HireDate = DateTime.UtcNow,
            EmploymentStatus = "Active"
        };
        var response = ApiResponse<EmployeeDetailDto>.Ok(data);
        var json = System.Text.Json.JsonSerializer.Serialize(response);
        json.Should().Contain("EMP001");
    }
}

public class PaginatedListComplexTypeTests
{
    [Fact]
    public void PaginatedList_With_Dictionary_Items_Should_Serialize()
    {
        var items = new List<Dictionary<string, string>>
        {
            new() { ["key"] = "value1", ["label"] = "Label 1" },
            new() { ["key"] = "value2", ["label"] = "Label 2" }
        };
        var paged = PaginatedList<Dictionary<string, string>>.Create(items, 10, 1, 5);
        var json = System.Text.Json.JsonSerializer.Serialize(paged);
        json.Should().Contain("key");
        json.Should().Contain("value1");
    }

    [Fact]
    public void PaginatedList_With_Complex_Objects_Should_Serialize()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m,
            TotalStock = i * 100
        }).ToList();
        var paged = PaginatedList<ProductListDto>.Create(items, 25, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged);
        json.Should().Contain("SKU001");
    }
}

public class ChartDataComplexTypeTests
{
    [Fact]
    public void ChartData_With_Many_Datasets_Should_Serialize()
    {
        var chart = new ChartDataDto
        {
            Labels = Enumerable.Range(1, 50).Select(i => $"Label{i}").ToList(),
            Datasets = Enumerable.Range(1, 20).Select(ds => new ChartDatasetDto
            {
                Label = $"Dataset{ds}",
                Data = Enumerable.Range(1, 50).Select(d => (decimal)(d * ds * 1.5m)).ToList(),
                BackgroundColor = $"#{ds:X6}",
                BorderColor = $"#{ds + 100:X6}",
                BorderWidth = ds % 3
            }).ToList()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart);
        json.Should().Contain("Dataset1");
        json.Should().Contain("Dataset20");
    }
}

public class ImportResultComplexTypeTests
{
    [Fact]
    public void ImportResult_With_Complex_Errors_Should_Serialize()
    {
        var result = new ImportResult
        {
            TotalRows = 500,
            SuccessCount = 450,
            ErrorCount = 50,
            Errors = Enumerable.Range(1, 50).Select(i => new ImportError
            {
                RowNumber = i * 10,
                Message = $"Row {i * 10}: Multiple validation errors - 'Email' is invalid, 'Phone' is required, 'Amount' must be positive",
                Column = "Email,Phone,Amount",
                Value = $"invalid-data-{i}"
            }).ToList()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(result);
        json.Should().Contain("Multiple validation errors");
    }
}

public class DashboardMetricComplexTypeTests
{
    [Fact]
    public void DashboardMetricDto_With_Complex_Configuration_Should_Serialize()
    {
        var metric = new DashboardMetricDto
        {
            Title = "Revenue",
            Value = 1000000m,
            PreviousValue = 850000m,
            Icon = "dollar-sign",
            Color = "green",
            Target = 1200000m,
            Trend = "up"
        };
        var json = System.Text.Json.JsonSerializer.Serialize(metric);
        json.Should().Contain("Revenue");
        json.Should().Contain("1000000");
    }
}
