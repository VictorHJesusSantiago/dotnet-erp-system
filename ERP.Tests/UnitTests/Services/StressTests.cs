using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOS.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOS.Sales;
using ERP.Application.DTOS.ProjectManagement;
using ERP.Application.DTOS.CRM;
using ERP.Application.DTOs.Manufacturing;
using ERP.Application.DTOS.SupplyChain;
using ERP.Application.DTOS.DocumentManagement;
using ERP.Application.DTOS.Reporting;
using ERP.Application.DTOS.UserManagement;
using ERP.Application.DTOS.Settings;
using ERP.Application.DTOS.Email;
using ERP.Application.DTOs.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ApiResponseStressTests
{
    [Fact]
    public void Concurrent_ApiResponse_Creation_Should_Be_Thread_Safe()
    {
        var tasks = Enumerable.Range(1, 1000).Select(i => Task.Run(() =>
        {
            var response = ApiResponse<int>.Ok(i);
            return response;
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(1000);
        results.All(r => r.Success).Should().BeTrue();
    }

    [Fact]
    public void Concurrent_ApiResponse_Serialization_Should_Be_Thread_Safe()
    {
        var responses = Enumerable.Range(1, 1000).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var tasks = responses.Select(r => Task.Run(() =>
        {
            var json = System.Text.Json.JsonSerializer.Serialize(r);
            return json;
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(1000);
        results.All(r => r.Contains("success")).Should().BeTrue();
    }
}

public class PaginatedListStressTests
{
    [Fact]
    public void Concurrent_PaginatedList_Creation_Should_Be_Thread_Safe()
    {
        var tasks = Enumerable.Range(1, 1000).Select(i => Task.Run(() =>
        {
            var items = Enumerable.Range(1, 10).Select(j => $"Item{j}").ToList();
            return PaginatedList<string>.Create(items, 10000, i, 10);
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(1000);
    }

    [Fact]
    public void Concurrent_PaginatedList_Serialization_Should_Be_Thread_Safe()
    {
        var pagedLists = Enumerable.Range(1, 1000).Select(i => PaginatedList<string>.Create(new List<string> { $"Item{i}" }, 10000, i, 10)).ToList();
        var tasks = pagedLists.Select(p => Task.Run(() =>
        {
            var json = System.Text.Json.JsonSerializer.Serialize(p);
            return json;
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(1000);
    }
}

public class ChartDataStressTests
{
    [Fact]
    public void Concurrent_ChartData_Creation_Should_Be_Thread_Safe()
    {
        var tasks = Enumerable.Range(1, 1000).Select(i => Task.Run(() =>
        {
            var chart = new ChartDataDto
            {
                Labels = Enumerable.Range(1, 10).Select(l => $"Label{l}").ToList(),
                Datasets = new List<ChartDatasetDto>
                {
                    new() { Label = $"Dataset{i}", Data = Enumerable.Range(1, 10).Select(d => (decimal)(d * i)).ToList() }
                }
            };
            return chart;
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(1000);
    }
}

public class DtoStressTests
{
    [Fact]
    public void Concurrent_Dto_Creation_Should_Be_Thread_Safe()
    {
        var tasks = Enumerable.Range(1, 1000).Select(i => Task.Run(() =>
        {
            var employee = new EmployeeListDto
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
            return employee;
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(1000);
        results.Select(e => e.EmployeeCode).Distinct().Should().HaveCount(1000);
    }

    [Fact]
    public void Concurrent_Dto_Serialization_Should_Be_Thread_Safe()
    {
        var dtos = Enumerable.Range(1, 1000).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D5}",
            FirstName = $"First{i}",
            LastName = $"Last{i}"
        }).ToList();

        var tasks = dtos.Select(d => Task.Run(() =>
        {
            var json = System.Text.Json.JsonSerializer.Serialize(d);
            return json;
        })).ToArray();

        Task.WaitAll(tasks);
        var results = tasks.Select(t => t.Result).ToList();
        results.Should().HaveCount(1000);
    }
}
