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

public class ApiResponseAdvancedComplexSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    [Fact]
    public void ApiResponse_With_Very_Complex_Data_Should_Serialize()
    {
        var data = new Dictionary<string, List<Dictionary<string, object>>>
        {
            ["departments"] = new List<Dictionary<string, object>>
            {
                new() { ["name"] = "Engineering", ["count"] = 50, ["budget"] = 1000000 },
                new() { ["name"] = "HR", ["count"] = 10, ["budget"] = 200000 }
            }
        };
        var response = ApiResponse<Dictionary<string, List<Dictionary<string, object>>>>.Ok(data);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("Engineering");
        json.Should().Contain("HR");
    }

    [Fact]
    public void ApiResponse_With_Nested_Collections_Should_Serialize()
    {
        var data = new List<Dictionary<string, List<int>>>
        {
            new() { ["q1"] = new List<int> { 100, 200, 300 }, ["q2"] = new List<int> { 150, 250, 350 } },
            new() { ["q1"] = new List<int> { 110, 210, 310 }, ["q2"] = new List<int> { 160, 260, 360 } }
        };
        var response = ApiResponse<List<Dictionary<string, List<int>>>>.Ok(data);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("q1");
        json.Should().Contain("q2");
    }

    [Fact]
    public void ApiResponse_With_Complex_DateTime_Should_Serialize()
    {
        var data = new Dictionary<string, DateTime>
        {
            ["created"] = DateTime.UtcNow,
            ["updated"] = DateTime.UtcNow.AddHours(-1),
            ["expires"] = DateTime.UtcNow.AddDays(30)
        };
        var response = ApiResponse<Dictionary<string, DateTime>>.Ok(data);
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        json.Should().Contain("created");
    }
}

public class PaginatedListAdvancedComplexSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    [Fact]
    public void PaginatedList_With_Very_Complex_Items_Should_Serialize()
    {
        var items = Enumerable.Range(1, 5).Select(i => new CustomerDetailDto
        {
            Id = Guid.NewGuid(),
            CustomerCode = $"CUST{i:D3}",
            Name = $"Customer {i}",
            Email = $"customer{i}@test.com",
            Phone = $"+1-555-{i:D4}",
            Website = $"https://customer{i}.com",
            Industry = i % 3 == 0 ? "Technology" : i % 3 == 1 ? "Manufacturing" : "Retail",
            EmployeeCount = i * 10,
            AnnualRevenue = i * 100000m,
            CreditLimit = i * 10000m,
            PaymentTermsDays = 30,
            DiscountPercentage = i % 5,
            TaxId = $"US-{i:D8}",
            IsActive = true,
            Address = new AddressDto
            {
                Street = $"{i} Business Ave",
                City = "Chicago",
                State = "IL",
                ZipCode = "60601",
                Country = "USA"
            },
            Contacts = Enumerable.Range(1, 3).Select(j => new CustomerContactDto
            {
                Id = Guid.NewGuid(),
                Name = $"Contact {i}_{j}",
                Title = j == 1 ? "CEO" : j == 2 ? "CTO" : "CFO",
                Email = $"contact{i}_{j}@customer{i}.com",
                Phone = $"+1-555-{i}{j:D4}",
                IsPrimary = j == 1
            }).ToList()
        }).ToList();
        var paged = PaginatedList<CustomerDetailDto>.Create(items, 25, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        json.Should().Contain("CUST001");
        json.Should().Contain("Contacts");
    }
}

public class ChartDataAdvancedComplexSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    [Fact]
    public void ChartData_With_Very_Complex_Datasets_Should_Serialize()
    {
        var chart = new ChartDataDto
        {
            Labels = Enumerable.Range(1, 100).Select(i => $"Label{i}").ToList(),
            Datasets = Enumerable.Range(1, 20).Select(ds => new ChartDatasetDto
            {
                Label = $"Dataset{ds}",
                Data = Enumerable.Range(1, 100).Select(d => (decimal)(d * ds * 1.5m)).ToList(),
                BackgroundColor = $"rgba({ds * 10}, {ds * 5}, {ds * 2}, 0.5)",
                BorderColor = $"rgb({ds * 10}, {ds * 5}, {ds * 2})",
                BorderWidth = ds % 5
            }).ToList()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart, _options);
        json.Should().Contain("Dataset1");
        json.Should().Contain("Dataset20");
    }
}

public class ImportResultAdvancedComplexSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    [Fact]
    public void ImportResult_With_Very_Complex_Errors_Should_Serialize()
    {
        var result = new ImportResult
        {
            TotalRows = 10000,
            SuccessCount = 9500,
            ErrorCount = 500,
            Errors = Enumerable.Range(1, 500).Select(i => new ImportError
            {
                RowNumber = i * 20,
                Message = $"Row {i * 20}: Multiple validation errors - 'Email' must be valid, 'Phone' must match pattern, 'Amount' must be positive, 'Date' must be in range",
                Column = "Email,Phone,Amount,Date",
                Value = $"invalid-data-{i}"
            }).ToList()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(result, _options);
        json.Should().Contain("Multiple validation errors");
    }
}

public class DashboardMetricAdvancedComplexSerializationTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    [Fact]
    public void DashboardMetricDto_With_Very_Complex_Configuration_Should_Serialize()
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
        var json = System.Text.Json.JsonSerializer.Serialize(metric, _options);
        json.Should().Contain("Revenue");
        json.Should().Contain("1000000");
    }
}
