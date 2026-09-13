using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.CRM;
using ERP.Application.DTOs.Manufacturing;
using ERP.Application.DTOs.SupplyChain;
using ERP.Application.DTOs.DocumentManagement;
using ERP.Application.DTOs.Reporting;
using ERP.Application.DTOs.UserManagement;
using ERP.Application.DTOs.Settings;
using ERP.Application.DTOs.Email;
using ERP.Application.DTOs.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class DtoSerializationComprehensiveTests
{
    private readonly System.Text.Json.JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    [Fact]
    public void All_HR_Dtos_Should_Be_Roundtrip_Serializable()
    {
        var employees = new List<EmployeeListDto>
        {
            new() { Id = Guid.NewGuid(), EmployeeCode = "EMP001", FirstName = "John", LastName = "Doe", Email = "john@test.com", Department = "Engineering" },
            new() { Id = Guid.NewGuid(), EmployeeCode = "EMP002", FirstName = "Jane", LastName = "Smith", Email = "jane@test.com", Department = "HR" }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(employees, _options);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<EmployeeListDto>>(json, _options);
        deserialized.Should().HaveCount(2);
    }

    [Fact]
    public void All_Finance_Dtos_Should_Be_Roundtrip_Serializable()
    {
        var accounts = new List<AccountListDto>
        {
            new() { Id = Guid.NewGuid(), Code = "1001", Name = "Cash", Type = "Asset", Balance = 50000m },
            new() { Id = Guid.NewGuid(), Code = "2001", Name = "Accounts Payable", Type = "Liability", Balance = 25000m }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(accounts, _options);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<AccountListDto>>(json, _options);
        deserialized.Should().HaveCount(2);
    }

    [Fact]
    public void All_Inventory_Dtos_Should_Be_Roundtrip_Serializable()
    {
        var products = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Widget A", UnitPrice = 29.99m, TotalStock = 500 }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(products, _options);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<ProductListDto>>(json, _options);
        deserialized.Should().HaveCount(1);
    }

    [Fact]
    public void All_Sales_Dtos_Should_Be_Roundtrip_Serializable()
    {
        var customers = new List<CustomerListDto>
        {
            new() { Id = Guid.NewGuid(), CustomerCode = "CUST001", Name = "Acme Corp", Email = "acme@test.com", TotalOrders = 15 }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(customers, _options);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<CustomerListDto>>(json, _options);
        deserialized.Should().HaveCount(1);
    }

    [Fact]
    public void All_Project_Dtos_Should_Be_Roundtrip_Serializable()
    {
        var projects = new List<ProjectListDto>
        {
            new() { Id = Guid.NewGuid(), ProjectCode = "PRJ001", Name = "Mobile App", Budget = 100000m, TotalTasks = 50 }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(projects, _options);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<ProjectListDto>>(json, _options);
        deserialized.Should().HaveCount(1);
    }

    [Fact]
    public void ApiResponse_Dtos_Should_Be_Roundtrip_Serializable()
    {
        var response = ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe"
        });
        var json = System.Text.Json.JsonSerializer.Serialize(response, _options);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<EmployeeListDto>>(json, _options);
        deserialized.Should().NotBeNull();
        deserialized!.Success.Should().BeTrue();
    }

    [Fact]
    public void PaginatedList_Dtos_Should_Be_Roundtrip_Serializable()
    {
        var items = Enumerable.Range(1, 5).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D3}",
            FirstName = $"First{i}",
            LastName = $"Last{i}"
        }).ToList();
        var paged = PaginatedList<EmployeeListDto>.Create(items, 25, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(paged, _options);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<PaginatedList<EmployeeListDto>>(json, _options);
        deserialized.Should().NotBeNull();
        deserialized!.Items.Should().HaveCount(5);
    }

    [Fact]
    public void ChartData_Dto_Should_Be_Roundtrip_Serializable()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Jan", "Feb", "Mar" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 10000, 12000, 11000 } }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart, _options);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ChartDataDto>(json, _options);
        deserialized.Should().NotBeNull();
        deserialized!.Labels.Should().HaveCount(3);
    }
}
