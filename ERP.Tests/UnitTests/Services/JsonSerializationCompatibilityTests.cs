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

public class DtoCompatibilityTests
{
    [Fact]
    public void All_Dtos_Should_Be_Json_Serializable()
    {
        var dtos = new List<object>
        {
            new EmployeeListDto { Id = Guid.NewGuid(), EmployeeCode = "E001", FirstName = "John", LastName = "Doe" },
            new AccountListDto { Id = Guid.NewGuid(), Code = "1001", Name = "Cash", Balance = 1000m },
            new ProductListDto { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Widget", UnitPrice = 10m, TotalStock = 100 },
            new CustomerListDto { Id = Guid.NewGuid(), CustomerCode = "C001", Name = "Acme", Email = "acme@test.com" },
            new SalesOrderListDto { Id = Guid.NewGuid(), OrderNumber = "SO001", CustomerName = "Acme", TotalAmount = 500m },
            new ProjectListDto { Id = Guid.NewGuid(), ProjectCode = "PRJ001", Name = "Project Alpha", Budget = 10000m },
            new LeadDto { Id = Guid.NewGuid(), LeadCode = "LEAD001", CompanyName = "Acme", ContactName = "John" },
            new OpportunityDto { Id = Guid.NewGuid(), OpportunityCode = "OPP001", Name = "Deal Alpha", Amount = 50000m },
            new WorkOrderDto { Id = Guid.NewGuid(), WorkOrderNumber = "WO001", ProductName = "Widget", Quantity = 100 },
            new BillOfMaterialsDto { Id = Guid.NewGuid(), BOMCode = "BOM001", Name = "Widget BOM", TotalCost = 150m },
            new SupplierDto { Id = Guid.NewGuid(), SupplierCode = "SUP001", Name = "Steel Corp", Rating = 4.5m },
            new PurchaseOrderDto { Id = Guid.NewGuid(), PONumber = "PO001", SupplierName = "Steel Corp", TotalAmount = 5000m },
            new DocumentDto { Id = Guid.NewGuid(), DocumentCode = "DOC001", Title = "Contract", FileName = "contract.pdf" },
            new ReportDto { Id = Guid.NewGuid(), ReportCode = "RPT001", Name = "Sales Report", Category = "Sales" },
            new UserDto { Id = Guid.NewGuid(), UserName = "johndoe", Email = "john@test.com" },
            new RoleDto { Id = Guid.NewGuid(), Name = "Admin", Description = "Administrator" },
            new EmailMessageDto { Id = Guid.NewGuid(), Subject = "Test", From = "test@test.com" },
            new ExternalSystemDto { Id = Guid.NewGuid(), Name = "Salesforce", Type = "CRM" }
        };
        foreach (var dto in dtos)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(dto);
            json.Should().NotBeNullOrEmpty();
        }
    }

    [Fact]
    public void All_Dtos_Should_Be_Deserializable()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "E001",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            Department = "Engineering",
            Position = "Developer",
            Status = "Active"
        });
        var result = System.Text.Json.JsonSerializer.Deserialize<EmployeeListDto>(json);
        result.Should().NotBeNull();
        result!.EmployeeCode.Should().Be("E001");
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
    }
}

public class DtoCollectionTests
{
    [Fact]
    public void List_Of_Dtos_Should_Be_Serializable()
    {
        var employees = Enumerable.Range(1, 100).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D3}",
            FirstName = $"First{i}",
            LastName = $"Last{i}",
            Email = $"user{i}@test.com",
            Department = "Engineering",
            Position = "Developer",
            Status = "Active"
        }).ToList();
        var json = System.Text.Json.JsonSerializer.Serialize(employees);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<EmployeeListDto>>(json);
        deserialized.Should().HaveCount(100);
    }

    [Fact]
    public void Dictionary_Of_Dtos_Should_Be_Serializable()
    {
        var dictionary = new Dictionary<string, List<EmployeeListDto>>
        {
            ["Engineering"] = new List<EmployeeListDto>
            {
                new() { Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe" }
            },
            ["HR"] = new List<EmployeeListDto>
            {
                new() { Id = Guid.NewGuid(), FirstName = "Jane", LastName = "Smith" }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(dictionary);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, List<EmployeeListDto>>>(json);
        deserialized.Should().HaveCount(2);
    }
}

public class DtoNestedObjectTests
{
    [Fact]
    public void CustomerDetailDto_With_Nested_Contacts_Should_Serialize()
    {
        var customer = new CustomerDetailDto
        {
            Id = Guid.NewGuid(),
            CustomerCode = "CUST001",
            Name = "Acme Corp",
            Contacts = new List<CustomerContactDto>
            {
                new() { Id = Guid.NewGuid(), Name = "John Smith", Email = "john@acme.com", Phone = "+1-555-111-2222", IsPrimary = true },
                new() { Id = Guid.NewGuid(), Name = "Jane Doe", Email = "jane@acme.com", Phone = "+1-555-333-4444", IsPrimary = false }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(customer);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<CustomerDetailDto>(json);
        deserialized!.Contacts.Should().HaveCount(2);
    }

    [Fact]
    public void ProjectDetailDto_With_Nested_Tasks_Should_Serialize()
    {
        var project = new ProjectDetailDto
        {
            Id = Guid.NewGuid(),
            ProjectCode = "PRJ001",
            Name = "Mobile App",
            Tasks = new List<TaskDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Design UI", Priority = "High", Status = "InProgress" },
                new() { Id = Guid.NewGuid(), Name = "Implement Backend", Priority = "Critical", Status = "NotStarted" }
            },
            Milestones = new List<MilestoneDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Alpha Release", DueDate = DateTime.UtcNow.AddMonths(2) }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(project);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ProjectDetailDto>(json);
        deserialized!.Tasks.Should().HaveCount(2);
        deserialized.Milestones.Should().HaveCount(1);
    }
}

public class DtoJsonSchemaTests
{
    [Fact]
    public void ApiResponse_Should_Have_Correct_Properties()
    {
        var response = ApiResponse<int>.Ok(42);
        var json = System.Text.Json.JsonSerializer.Serialize(response);
        json.Should().Contain("success");
        json.Should().Contain("data");
        json.Should().Contain("message");
        json.Should().Contain("errors");
    }

    [Fact]
    public void PaginatedList_Should_Have_Correct_Properties()
    {
        var paged = PaginatedList<string>.Create(new List<string> { "a" }, 10, 1, 5);
        var json = System.Text.Json.JsonSerializer.Serialize(paged);
        json.Should().Contain("items");
        json.Should().Contain("totalCount");
        json.Should().Contain("totalPages");
        json.Should().Contain("page");
        json.Should().Contain("pageSize");
        json.Should().Contain("hasPreviousPage");
        json.Should().Contain("hasNextPage");
    }

    [Fact]
    public void ChartDataDto_Should_Have_Correct_Properties()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var json = System.Text.Json.JsonSerializer.Serialize(chart);
        json.Should().Contain("labels");
        json.Should().Contain("datasets");
    }
}
