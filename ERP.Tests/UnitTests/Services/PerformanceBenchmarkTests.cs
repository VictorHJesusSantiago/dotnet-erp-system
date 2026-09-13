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

public class ApiResponsePerformanceTests
{
    [Fact]
    public void Create_Many_ApiResponses_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
        {
            var response = ApiResponse<int>.Ok(i);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(2000);
    }

    [Fact]
    public void Serialize_Many_ApiResponses_Should_Be_Fast()
    {
        var responses = Enumerable.Range(1, 1000).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        foreach (var response in responses)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(response);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(2000);
    }
}

public class PaginatedListPerformanceTests
{
    [Fact]
    public void Create_Many_PaginatedLists_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
        {
            var result = PaginatedList<string>.Create(new List<string>(), 1000000, 500000, 10);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(2000);
    }

    [Fact]
    public void Serialize_Many_PaginatedLists_Should_Be_Fast()
    {
        var pagedLists = Enumerable.Range(1, 1000).Select(i => PaginatedList<string>.Create(new List<string> { $"Item{i}" }, 1000, i, 10)).ToList();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        foreach (var paged in pagedLists)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(paged);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(2000);
    }
}

public class ChartDataPerformanceTests
{
    [Fact]
    public void Create_Many_ChartData_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            var chart = new ChartDataDto
            {
                Labels = Enumerable.Range(1, 100).Select(l => $"Label{l}").ToList(),
                Datasets = new List<ChartDatasetDto>
                {
                    new() { Label = "Data", Data = Enumerable.Range(1, 100).Select(d => (decimal)d).ToList() }
                }
            };
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(2000);
    }
}

public class DtoCreationPerformanceTests
{
    [Fact]
    public void Create_Many_EmployeeListDtos_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
        {
            var dto = new EmployeeListDto
            {
                Id = Guid.NewGuid(),
                EmployeeCode = $"EMP{i:D5}",
                FirstName = $"First{i}",
                LastName = $"Last{i}",
                Email = $"user{i}@test.com",
                Department = "Engineering",
                Position = "Developer",
                Status = "Active"
            };
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(2000);
    }

    [Fact]
    public void Create_Many_AccountListDtos_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
        {
            var dto = new AccountListDto
            {
                Id = Guid.NewGuid(),
                Code = $"{i:D4}",
                Name = $"Account {i}",
                Type = "Asset",
                Balance = i * 100m,
                Currency = "USD"
            };
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(2000);
    }

    [Fact]
    public void Create_Many_ProductListDtos_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 100000; i++)
        {
            var dto = new ProductListDto
            {
                Id = Guid.NewGuid(),
                SKU = $"SKU{i:D5}",
                Name = $"Product {i}",
                UnitPrice = i * 1.5m,
                CostPrice = i * 0.75m,
                TotalStock = i * 10,
                ReorderLevel = 50
            };
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(2000);
    }
}
