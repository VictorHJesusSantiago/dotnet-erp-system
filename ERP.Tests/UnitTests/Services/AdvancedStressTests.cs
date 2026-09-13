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

public class ApiResponseAdvancedStressTests
{
    [Fact]
    public void Concurrent_ApiResponse_With_Large_Data_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<ApiResponse<List<EmployeeListDto>>>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var employees = Enumerable.Range(1, 100).Select(j => new EmployeeListDto
            {
                Id = Guid.NewGuid(),
                EmployeeCode = $"EMP{i:D3}_{j:D3}",
                FirstName = $"First{i}_{j}",
                LastName = $"Last{i}_{j}",
                Email = $"user{i}_{j}@test.com",
                Department = "Engineering",
                Position = "Developer",
                HireDate = DateTime.UtcNow.AddYears(-j % 10),
                Status = "Active"
            }).ToList();
            var response = ApiResponse<List<EmployeeListDto>>.Ok(employees);
            concurrentBag.Add(response);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class PaginatedListAdvancedStressTests
{
    [Fact]
    public void Concurrent_PaginatedList_With_Large_Data_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<PaginatedList<ProductListDto>>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var items = Enumerable.Range(1, 100).Select(j => new ProductListDto
            {
                Id = Guid.NewGuid(),
                SKU = $"SKU{i:D3}_{j:D3}",
                Name = $"Product {i}_{j}",
                UnitPrice = i * j * 1.5m,
                CostPrice = i * j * 0.75m,
                TotalStock = i * j * 10,
                ReorderLevel = 50,
                Category = j % 3 == 0 ? "Electronics" : j % 3 == 1 ? "Clothing" : "Food",
                Brand = $"Brand{i}",
                IsActive = true
            }).ToList();
            var result = PaginatedList<ProductListDto>.Create(items, 10000, i, 10);
            concurrentBag.Add(result);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class DtoAdvancedStressTests
{
    [Fact]
    public void Concurrent_Complex_Dto_Creation_Should_Be_Thread_Safe()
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
            };
            concurrentBag.Add(customer);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class ApiResponseAdvancedSerializationStressTests
{
    [Fact]
    public void Concurrent_ApiResponse_Serialization_Should_Be_Thread_Safe()
    {
        var responses = Enumerable.Range(1, 1000).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<string>();
        var tasks = responses.Select(r => Task.Run(() =>
        {
            var json = System.Text.Json.JsonSerializer.Serialize(r);
            concurrentBag.Add(json);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(1000);
    }
}

public class PaginatedListAdvancedSerializationStressTests
{
    [Fact]
    public void Concurrent_PaginatedList_Serialization_Should_Be_Thread_Safe()
    {
        var pagedLists = Enumerable.Range(1, 1000).Select(i => PaginatedList<string>.Create(new List<string> { $"Item{i}" }, 10000, i, 10)).ToList();
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<string>();
        var tasks = pagedLists.Select(p => Task.Run(() =>
        {
            var json = System.Text.Json.JsonSerializer.Serialize(p);
            concurrentBag.Add(json);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(1000);
    }
}
