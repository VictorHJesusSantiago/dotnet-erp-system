using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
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

public class ApiResponseAdvancedPerformanceTests
{
    [Fact]
    public void Create_Many_ApiResponses_With_Complex_Data_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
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

public class PaginatedListAdvancedPerformanceTests
{
    [Fact]
    public void Create_Many_PaginatedLists_With_Complex_Data_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
        {
            var items = Enumerable.Range(1, 10).Select(j => new EmployeeListDto
            {
                Id = Guid.NewGuid(),
                EmployeeCode = $"EMP{j:D3}",
                FirstName = $"First{j}",
                LastName = $"Last{j}"
            }).ToList();
            var result = PaginatedList<EmployeeListDto>.Create(items, 100000, i, 10);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}

public class DtoAdvancedPerformanceTests
{
    [Fact]
    public void Create_Many_Complex_Dtos_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
        {
            var customer = new CustomerDetailDto
            {
                Id = Guid.NewGuid(),
                CustomerCode = $"CUST{i:D5}",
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
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }

    [Fact]
    public void Serialize_Many_Complex_Dtos_Should_Be_Fast()
    {
        var customers = Enumerable.Range(1, 1000).Select(i => new CustomerDetailDto
        {
            Id = Guid.NewGuid(),
            CustomerCode = $"CUST{i:D3}",
            Name = $"Customer {i}",
            Email = $"customer{i}@test.com",
            Contacts = new List<CustomerContactDto>
            {
                new() { Id = Guid.NewGuid(), Name = $"Contact {i}", Email = $"contact{i}@test.com" }
            }
        }).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        foreach (var customer in customers)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(customer);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }
}
