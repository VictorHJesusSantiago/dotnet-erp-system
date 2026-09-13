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

public class ApiResponseAdvancedJsonSerializationTests
{
    [Fact]
    public void ApiResponse_SerializeDeserialize()
    {
        var original = ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto
        {
            EmployeeCode = "EMP001",
            FirstName = "Alice",
            Department = "Engineering"
        });
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<EmployeeListDto>>(json);
        deserialized.Should().NotBeNull();
        deserialized!.Data.EmployeeCode.Should().Be("EMP001");
    }

    [Fact]
    public void ApiResponse_SerializeDeserialize_NullData()
    {
        var original = ApiResponse<EmployeeListDto>.Fail("Error occurred");
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<EmployeeListDto>>(json);
        deserialized.Should().NotBeNull();
        deserialized!.Messages.Should().Contain("Error occurred");
    }
}

public class PaginatedListAdvancedJsonSerializationTests
{
    [Fact]
    public void PaginatedList_SerializeDeserialize()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var original = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<PaginatedList<ProductListDto>>(json);
        deserialized.Should().NotBeNull();
        deserialized!.Items.Should().HaveCount(5);
        deserialized.TotalCount.Should().Be(5);
    }
}

public class ImportErrorAdvancedJsonSerializationTests
{
    [Fact]
    public void ImportError_SerializeDeserialize()
    {
        var original = new ImportError { RowNumber = 10, Column = "Email", Message = "Invalid" };
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ImportError>(json);
        deserialized.Should().NotBeNull();
        deserialized!.RowNumber.Should().Be(10);
    }
}

public class DashboardMetricAdvancedJsonSerializationTests
{
    [Fact]
    public void DashboardMetric_SerializeDeserialize()
    {
        var original = new DashboardMetricDto { Title = "Revenue", Value = 100000m, Color = "green" };
        var json = System.Text.Json.JsonSerializer.Serialize(original);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<DashboardMetricDto>(json);
        deserialized.Should().NotBeNull();
        deserialized!.Title.Should().Be("Revenue");
    }
}
