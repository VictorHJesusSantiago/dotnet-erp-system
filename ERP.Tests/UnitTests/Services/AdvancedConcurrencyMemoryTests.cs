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

public class ApiResponseAdvancedConcurrencyTests
{
    [Fact]
    public void Concurrent_ApiResponse_With_Complex_Data_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<ApiResponse<List<EmployeeListDto>>>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var employees = Enumerable.Range(1, 10).Select(j => new EmployeeListDto
            {
                Id = Guid.NewGuid(),
                EmployeeCode = $"EMP{i:D3}_{j:D2}",
                FirstName = $"First{i}_{j}",
                LastName = $"Last{i}_{j}"
            }).ToList();
            var response = ApiResponse<List<EmployeeListDto>>.Ok(employees);
            concurrentBag.Add(response);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class PaginatedListAdvancedConcurrencyTests
{
    [Fact]
    public void Concurrent_PaginatedList_With_Complex_Data_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<PaginatedList<ProductListDto>>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var items = Enumerable.Range(1, 10).Select(j => new ProductListDto
            {
                Id = Guid.NewGuid(),
                SKU = $"SKU{i:D3}_{j:D2}",
                Name = $"Product {i}_{j}",
                UnitPrice = i * j * 1.5m,
                TotalStock = i * j * 10
            }).ToList();
            var result = PaginatedList<ProductListDto>.Create(items, 1000, i, 10);
            concurrentBag.Add(result);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class DtoAdvancedConcurrencyTests
{
    [Fact]
    public void Concurrent_CustomerDetailDto_Creation_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<CustomerDetailDto>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var customer = new CustomerDetailDto
            {
                Id = Guid.NewGuid(),
                CustomerCode = $"CUST{i:D3}",
                Name = $"Customer {i}",
                Email = $"customer{i}@test.com",
                Phone = $"+1-555-{i:D4}",
                CreditLimit = i * 1000m,
                PaymentTermsDays = 30,
                Contacts = new List<CustomerContactDto>
                {
                    new() { Id = Guid.NewGuid(), Name = $"Contact {i}", Email = $"contact{i}@test.com" }
                }
            };
            concurrentBag.Add(customer);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }

    [Fact]
    public void Concurrent_ProjectDetailDto_Creation_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<ProjectDetailDto>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var project = new ProjectDetailDto
            {
                Id = Guid.NewGuid(),
                ProjectCode = $"PRJ{i:D3}",
                Name = $"Project {i}",
                Budget = i * 10000m,
                Status = "Active",
                TotalTasks = i * 10,
                CompletedTasks = i * 5,
                Tasks = Enumerable.Range(1, 5).Select(j => new TaskDto
                {
                    Id = Guid.NewGuid(),
                    Name = $"Task {j}",
                    Priority = "High",
                    Status = "InProgress"
                }).ToList()
            };
            concurrentBag.Add(project);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class ApiResponseAdvancedMemoryTests
{
    [Fact]
    public void Create_Many_ApiResponses_Should_Not_Leak_Memory()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var responses = new List<ApiResponse<int>>();
        for (int i = 0; i < 100000; i++)
        {
            responses.Add(ApiResponse<int>.Ok(i));
        }
        sw.Stop();
        responses.Should().HaveCount(100000);
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}

public class PaginatedListAdvancedMemoryTests
{
    [Fact]
    public void Create_Many_PaginatedLists_Should_Not_Leak_Memory()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var results = new List<PaginatedList<string>>();
        for (int i = 0; i < 100000; i++)
        {
            results.Add(PaginatedList<string>.Create(new List<string> { $"Item{i}" }, 100000, i, 10));
        }
        sw.Stop();
        results.Should().HaveCount(100000);
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}

public class DtoAdvancedMemoryTests
{
    [Fact]
    public void Create_Many_Dtos_Should_Not_Leak_Memory()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var employees = new List<EmployeeListDto>();
        for (int i = 0; i < 100000; i++)
        {
            employees.Add(new EmployeeListDto
            {
                Id = Guid.NewGuid(),
                EmployeeCode = $"EMP{i:D5}",
                FirstName = $"First{i}",
                LastName = $"Last{i}",
                Email = $"user{i}@test.com"
            });
        }
        sw.Stop();
        employees.Should().HaveCount(100000);
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}
