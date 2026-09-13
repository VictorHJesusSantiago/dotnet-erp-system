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

public class DtoLargeDatasetTests
{
    [Fact]
    public void Serialize_Very_Large_Employee_List()
    {
        var employees = Enumerable.Range(1, 5000).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D5}",
            FirstName = $"FirstName{i}",
            LastName = $"LastName{i}",
            Email = $"employee{i}@company.com",
            Phone = $"+1-555-{i:D4}",
            Department = i % 5 == 0 ? "Engineering" : i % 5 == 1 ? "HR" : i % 5 == 2 ? "Sales" : i % 5 == 3 ? "Finance" : "Marketing",
            Position = $"Position{i}",
            HireDate = DateTime.UtcNow.AddYears(-i % 10),
            Status = "Active"
        }).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var json = System.Text.Json.JsonSerializer.Serialize(employees);
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }

    [Fact]
    public void Deserialize_Very_Large_Employee_List()
    {
        var employees = Enumerable.Range(1, 5000).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D5}",
            FirstName = $"FirstName{i}",
            LastName = $"LastName{i}",
            Email = $"employee{i}@company.com"
        }).ToList();
        var json = System.Text.Json.JsonSerializer.Serialize(employees);

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<EmployeeListDto>>(json);
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
        deserialized.Should().HaveCount(5000);
    }

    [Fact]
    public void Paginate_Very_Large_Dataset()
    {
        var items = Enumerable.Range(1, 100000).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D6}",
            Name = $"Product {i}",
            UnitPrice = i * 1.5m,
            TotalStock = i * 10
        }).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var paged = PaginatedList<ProductListDto>.Create(items, items.Count, 1, 100);
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
        paged.TotalPages.Should().Be(1000);
    }

    [Fact]
    public void Create_Many_ChartDataObjects()
    {
        var charts = Enumerable.Range(1, 100).Select(i => new ChartDataDto
        {
            Labels = Enumerable.Range(1, 50).Select(l => $"Label{l}").ToList(),
            Datasets = Enumerable.Range(1, 5).Select(ds => new ChartDatasetDto
            {
                Label = $"Dataset{ds}",
                Data = Enumerable.Range(1, 50).Select(d => (decimal)(d * ds * i)).ToList()
            }).ToList()
        }).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var json = System.Text.Json.JsonSerializer.Serialize(charts);
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}

public class DtoConcurrentAccessTests
{
    [Fact]
    public void Concurrent_ApiResponse_Creation_Should_Be_Thread_Safe()
    {
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var response = ApiResponse<int>.Ok(i);
            return response;
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(100);
        results.All(r => r.Success).Should().BeTrue();
    }

    [Fact]
    public void Concurrent_PaginatedList_Creation_Should_Be_Thread_Safe()
    {
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var items = Enumerable.Range(1, 10).Select(j => $"Item{j}").ToList();
            return PaginatedList<string>.Create(items, 100, i, 10);
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(100);
    }

    [Fact]
    public void Concurrent_Dto_Serialization_Should_Be_Thread_Safe()
    {
        var employees = Enumerable.Range(1, 100).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D3}",
            FirstName = $"First{i}",
            LastName = $"Last{i}"
        }).ToList();

        var tasks = employees.Select(e => Task.Run(() =>
        {
            var json = System.Text.Json.JsonSerializer.Serialize(e);
            return json;
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(100);
        results.All(r => r.Contains("employeeCode")).Should().BeTrue();
    }
}
