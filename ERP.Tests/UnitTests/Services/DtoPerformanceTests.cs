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

public class DtoPerformanceTests
{
    [Fact]
    public void Serialize_Large_Collection_Should_Be_Fast()
    {
        var items = Enumerable.Range(1, 10000).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D5}",
            FirstName = $"First{i}",
            LastName = $"Last{i}",
            Email = $"user{i}@test.com",
            Department = "Engineering",
            Position = "Developer"
        }).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var json = System.Text.Json.JsonSerializer.Serialize(items);
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
    }

    [Fact]
    public void Deserialize_Large_Collection_Should_Be_Fast()
    {
        var items = Enumerable.Range(1, 10000).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D5}",
            FirstName = $"First{i}",
            LastName = $"Last{i}",
            Email = $"user{i}@test.com"
        }).ToList();
        var json = System.Text.Json.JsonSerializer.Serialize(items);

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<EmployeeListDto>>(json);
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(5000);
        deserialized.Should().HaveCount(10000);
    }

    [Fact]
    public void Create_Many_PaginatedLists_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            var result = PaginatedList<string>.Create(new List<string>(), 1000000, 500000, 10);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(1000);
    }

    [Fact]
    public void Create_Many_ApiResponses_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            var response = ApiResponse<int>.Ok(i);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(1000);
    }

    [Fact]
    public void Serialize_Deserialize_ChartData_Should_Be_Fast()
    {
        var chart = new ChartDataDto
        {
            Labels = Enumerable.Range(1, 100).Select(i => $"Label{i}").ToList(),
            Datasets = Enumerable.Range(1, 10).Select(ds => new ChartDatasetDto
            {
                Label = $"Dataset{ds}",
                Data = Enumerable.Range(1, 100).Select(d => (decimal)(d * ds * 1.5)).ToList()
            }).ToList()
        };

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var json = System.Text.Json.JsonSerializer.Serialize(chart);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<ChartDataDto>(json);
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(1000);
        deserialized!.Datasets.Should().HaveCount(10);
    }
}

public class DtoMemoryTests
{
    [Fact]
    public void Create_Many_Dtos_Should_Not_Throw()
    {
        Action act = () =>
        {
            for (int i = 0; i < 100000; i++)
            {
                var dto = new EmployeeListDto
                {
                    Id = Guid.NewGuid(),
                    EmployeeCode = $"EMP{i:D5}",
                    FirstName = $"First{i}",
                    LastName = $"Last{i}",
                    Email = $"user{i}@test.com"
                };
            }
        };
        act.Should().NotThrow();
    }

    [Fact]
    public void Serialize_Deserialize_Many_Times_Should_Not_Throw()
    {
        Action act = () =>
        {
            for (int i = 0; i < 1000; i++)
            {
                var dto = new ApiResponse<int>.Ok(i);
                var json = System.Text.Json.JsonSerializer.Serialize(dto);
                var deserialized = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<int>>(json);
            }
        };
        act.Should().NotThrow();
    }
}
