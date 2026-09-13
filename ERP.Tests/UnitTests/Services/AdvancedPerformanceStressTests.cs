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

public class ApiResponseAdvancedPerformanceStressTests
{
    [Fact]
    public void Create_Many_ApiResponses_With_Very_Large_Data_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            var response = ApiResponse<List<EmployeeListDto>>.Ok(new List<EmployeeListDto>
            {
                new() { Id = Guid.NewGuid(), EmployeeCode = $"EMP{i:D5}", FirstName = $"First{i}", LastName = $"Last{i}" }
            });
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }

    [Fact]
    public void Serialize_Many_Complex_ApiResponses_Should_Be_Fast()
    {
        var responses = Enumerable.Range(1, 1000).Select(i => ApiResponse<List<EmployeeListDto>>.Ok(new List<EmployeeListDto>
        {
            new() { Id = Guid.NewGuid(), EmployeeCode = $"EMP{i:D3}", FirstName = $"First{i}", LastName = $"Last{i}" }
        })).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        foreach (var response in responses)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(response);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}

public class PaginatedListAdvancedPerformanceStressTests
{
    [Fact]
    public void Create_Many_PaginatedLists_With_Very_Large_Data_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            var items = Enumerable.Range(1, 100).Select(j => new ProductListDto
            {
                Id = Guid.NewGuid(),
                SKU = $"SKU{i:D3}_{j:D3}",
                Name = $"Product {i}_{j}",
                UnitPrice = i * j * 1.5m,
                TotalStock = i * j * 10
            }).ToList();
            var result = PaginatedList<ProductListDto>.Create(items, 1000000, i, 100);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}

public class DtoAdvancedPerformanceStressTests
{
    [Fact]
    public void Create_Many_Complex_Dtos_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            var project = new ProjectDetailDto
            {
                Id = Guid.NewGuid(),
                ProjectCode = $"PRJ{i:D5}",
                Name = $"Project {i}",
                Description = $"Description for project {i}",
                Budget = i * 10000m,
                SpentAmount = i * 5000m,
                StartDate = DateTime.UtcNow.AddMonths(-i % 12),
                EndDate = DateTime.UtcNow.AddMonths(12 - i % 12),
                Status = "Active",
                Priority = i % 4 == 0 ? "Critical" : i % 4 == 1 ? "High" : i % 4 == 2 ? "Medium" : "Low",
                TotalTasks = i * 10,
                CompletedTasks = i * 5,
                Tasks = Enumerable.Range(1, 5).Select(j => new TaskDto
                {
                    Id = Guid.NewGuid(),
                    Name = $"Task {j}",
                    Priority = "High",
                    Status = "InProgress"
                }).ToList(),
                Milestones = new List<MilestoneDto>
                {
                    new() { Id = Guid.NewGuid(), Name = "Alpha Release", DueDate = DateTime.UtcNow.AddMonths(2) }
                }
            };
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }

    [Fact]
    public void Serialize_Many_Complex_Dtos_Should_Be_Fast()
    {
        var projects = Enumerable.Range(1, 1000).Select(i => new ProjectDetailDto
        {
            Id = Guid.NewGuid(),
            ProjectCode = $"PRJ{i:D3}",
            Name = $"Project {i}",
            Budget = i * 10000m,
            Status = "Active",
            Tasks = Enumerable.Range(1, 5).Select(j => new TaskDto
            {
                Id = Guid.NewGuid(),
                Name = $"Task {j}",
                Priority = "High",
                Status = "InProgress"
            }).ToList()
        }).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        foreach (var project in projects)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(project);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}
