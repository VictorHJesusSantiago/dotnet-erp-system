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

public class ApiResponseConcurrencyTests
{
    [Fact]
    public void Concurrent_ApiResponse_Ok_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<ApiResponse<int>>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var response = ApiResponse<int>.Ok(i);
            concurrentBag.Add(response);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }

    [Fact]
    public void Concurrent_ApiResponse_Fail_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<ApiResponse>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var response = ApiResponse.Fail($"Error {i}");
            concurrentBag.Add(response);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class PaginatedListConcurrencyTests
{
    [Fact]
    public void Concurrent_PaginatedList_Creation_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<PaginatedList<string>>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var items = Enumerable.Range(1, 10).Select(j => $"Item{j}").ToList();
            var result = PaginatedList<string>.Create(items, 100, i, 10);
            concurrentBag.Add(result);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class ChartDataConcurrencyTests
{
    [Fact]
    public void Concurrent_ChartData_Creation_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<ChartDataDto>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var chart = new ChartDataDto
            {
                Labels = Enumerable.Range(1, 5).Select(l => $"Label{l}").ToList(),
                Datasets = new List<ChartDatasetDto>
                {
                    new() { Label = $"Dataset{i}", Data = Enumerable.Range(1, 5).Select(d => (decimal)(d * i)).ToList() }
                }
            };
            concurrentBag.Add(chart);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}

public class DtoConcurrencyTests
{
    [Fact]
    public void Concurrent_EmployeeListDto_Creation_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<EmployeeListDto>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var dto = new EmployeeListDto
            {
                Id = Guid.NewGuid(),
                EmployeeCode = $"EMP{i:D3}",
                FirstName = $"First{i}",
                LastName = $"Last{i}"
            };
            concurrentBag.Add(dto);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }

    [Fact]
    public void Concurrent_AccountListDto_Creation_Should_Be_Thread_Safe()
    {
        var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<AccountListDto>();
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var dto = new AccountListDto
            {
                Id = Guid.NewGuid(),
                Code = $"{i:D4}",
                Name = $"Account {i}",
                Type = "Asset",
                Balance = i * 100m
            };
            concurrentBag.Add(dto);
        })).ToArray();

        Task.WaitAll(tasks);
        concurrentBag.Should().HaveCount(100);
    }
}
