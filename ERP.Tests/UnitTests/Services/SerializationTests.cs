using FluentAssertions;
using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class IntegrationTestsFromSerializationTests
{
    [Fact]
    public void ApiResponse_Should_Be_Serializable()
    {
        var response = ApiResponse<string>.Ok("data", "Success");
        var json = System.Text.Json.JsonSerializer.Serialize(response);
        json.Should().NotBeNullOrEmpty();
        json.Should().Contain("data");
        json.Should().Contain("Success");
    }

    [Fact]
    public void PaginatedList_Should_Be_Serializable()
    {
        var list = PaginatedList<string>.Create(
            new List<string> { "a", "b" }, 10, 1, 5);
        var json = System.Text.Json.JsonSerializer.Serialize(list);
        json.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void EmployeeListDto_Should_Be_Serializable()
    {
        var dto = new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe"
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("John");
        json.Should().Contain("Doe");
    }

    [Fact]
    public void AccountListDto_Should_Be_Serializable()
    {
        var dto = new AccountListDto
        {
            Id = Guid.NewGuid(),
            Code = "1001",
            Name = "Cash",
            Balance = 5000m
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("Cash");
    }

    [Fact]
    public void ProductListDto_Should_Be_Serializable()
    {
        var dto = new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = "SKU001",
            Name = "Widget",
            UnitPrice = 29.99m,
            TotalStock = 100
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("Widget");
    }

    [Fact]
    public void CustomerListDto_Should_Be_Serializable()
    {
        var dto = new CustomerListDto
        {
            Id = Guid.NewGuid(),
            CustomerCode = "CUST001",
            Name = "Acme Corp"
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("Acme");
    }

    [Fact]
    public void ProjectListDto_Should_Be_Serializable()
    {
        var dto = new ProjectListDto
        {
            Id = Guid.NewGuid(),
            ProjectCode = "PRJ001",
            Name = "Website Redesign",
            TotalTasks = 10,
            CompletedTasks = 5
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("Website");
    }

    [Fact]
    public void DashboardMetricDto_Should_Be_Serializable()
    {
        var dto = new DashboardMetricDto
        {
            Name = "Revenue",
            Value = 100000m
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("Revenue");
    }

    [Fact]
    public void ChartDataDto_Should_Be_Serializable()
    {
        var dto = new ChartDataDto
        {
            Label = "January",
            Value = 50000m,
            Color = "#4CAF50"
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("January");
    }

    [Fact]
    public void NotificationDto_Should_Be_Serializable()
    {
        var dto = new NotificationDto
        {
            Id = Guid.NewGuid(),
            Title = "New Order",
            Message = "You have a new order",
            IsRead = false
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("New Order");
    }

    [Fact]
    public void AuditLogDto_Should_Be_Serializable()
    {
        var dto = new AuditLogDto
        {
            Id = Guid.NewGuid(),
            Action = "Create",
            EntityName = "Employee",
            EntityId = Guid.NewGuid()
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().Contain("Create");
    }

    [Fact]
    public void DateRangeDto_Should_Be_Serializable()
    {
        var dto = new DateRangeDto
        {
            StartDate = new DateTime(2024, 1, 1),
            EndDate = new DateTime(2024, 12, 31)
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dto);
        json.Should().NotBeNullOrEmpty();
    }
}

public class DeserializationTests
{
    [Fact]
    public void Should_Deserialize_EmployeeListDto()
    {
        var json = """{"id":"12345678-1234-1234-1234-123456789012","employeeCode":"EMP001","firstName":"John","lastName":"Doe","email":"john@test.com"}""";
        var dto = System.Text.Json.JsonSerializer.Deserialize<EmployeeListDto>(json);
        dto.Should().NotBeNull();
        dto!.FirstName.Should().Be("John");
        dto.LastName.Should().Be("Doe");
    }

    [Fact]
    public void Should_Deserialize_AccountListDto()
    {
        var json = """{"id":"12345678-1234-1234-1234-123456789012","code":"1001","name":"Cash","balance":5000}""";
        var dto = System.Text.Json.JsonSerializer.Deserialize<AccountListDto>(json);
        dto.Should().NotBeNull();
        dto!.Code.Should().Be("1001");
        dto.Name.Should().Be("Cash");
    }

    [Fact]
    public void Should_Deserialize_ProductListDto()
    {
        var json = """{"id":"12345678-1234-1234-1234-123456789012","sku":"SKU001","name":"Widget","unitPrice":29.99,"totalStock":100}""";
        var dto = System.Text.Json.JsonSerializer.Deserialize<ProductListDto>(json);
        dto.Should().NotBeNull();
        dto!.SKU.Should().Be("SKU001");
    }

    [Fact]
    public void Should_Deserialize_CustomerListDto()
    {
        var json = """{"id":"12345678-1234-1234-1234-123456789012","customerCode":"CUST001","name":"Acme Corp"}""";
        var dto = System.Text.Json.JsonSerializer.Deserialize<CustomerListDto>(json);
        dto.Should().NotBeNull();
        dto!.Name.Should().Be("Acme Corp");
    }

    [Fact]
    public void Should_Deserialize_ProjectListDto()
    {
        var json = """{"id":"12345678-1234-1234-1234-123456789012","projectCode":"PRJ001","name":"Website Redesign","totalTasks":10,"completedTasks":5}""";
        var dto = System.Text.Json.JsonSerializer.Deserialize<ProjectListDto>(json);
        dto.Should().NotBeNull();
        dto!.Name.Should().Be("Website Redesign");
    }

    [Fact]
    public void Should_Deserialize_DashboardMetricDto()
    {
        var json = """{"name":"Revenue","value":100000,"trend":"Up"}""";
        var dto = System.Text.Json.JsonSerializer.Deserialize<DashboardMetricDto>(json);
        dto.Should().NotBeNull();
        dto!.Name.Should().Be("Revenue");
    }

    [Fact]
    public void Should_Deserialize_ChartDataDto()
    {
        var json = """{"label":"January","value":50000,"color":"#4CAF50"}""";
        var dto = System.Text.Json.JsonSerializer.Deserialize<ChartDataDto>(json);
        dto.Should().NotBeNull();
        dto!.Label.Should().Be("January");
    }

    [Fact]
    public void Should_Deserialize_NotificationDto()
    {
        var json = """{"id":"12345678-1234-1234-1234-123456789012","title":"New Order","message":"You have a new order","isRead":false}""";
        var dto = System.Text.Json.JsonSerializer.Deserialize<NotificationDto>(json);
        dto.Should().NotBeNull();
        dto!.Title.Should().Be("New Order");
    }
}
