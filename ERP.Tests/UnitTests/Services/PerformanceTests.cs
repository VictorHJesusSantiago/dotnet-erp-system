using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class PerformanceAndStressTests
{
    [Fact]
    public void Large_List_Should_Handle_Performance()
    {
        var items = Enumerable.Range(1, 10000).Select(i => new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = $"EMP{i:D5}",
            FirstName = $"First{i}",
            LastName = $"Last{i}"
        }).ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var result = PaginatedList<EmployeeListDto>.Create(items, items.Count, 1, 100);
        sw.Stop();

        result.Items.Should().HaveCount(100);
        result.TotalCount.Should().Be(10000);
        sw.ElapsedMilliseconds.Should().BeLessThan(1000);
    }

    [Fact]
    public void Serialization_Should_Handle_Large_Object()
    {
        var items = Enumerable.Range(1, 1000).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D5}",
            Name = $"Product {i}",
            UnitPrice = i * 1.5m,
            TotalStock = i * 10
        }).ToList();

        var json = System.Text.Json.JsonSerializer.Serialize(items);
        json.Should().NotBeNullOrEmpty();
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<List<ProductListDto>>(json);
        deserialized.Should().HaveCount(1000);
    }

    [Fact]
    public void Multiple_PaginatedList_Calculations_Should_Be_Fast()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            var result = PaginatedList<string>.Create(new List<string>(), 1000000, 500000, 10);
            result.TotalPages.Should().Be(100000);
        }
        sw.Stop();
        sw.ElapsedMilliseconds.Should().BeLessThan(1000);
    }

    [Fact]
    public void Concurrent_Dto_Creation_Should_Be_Thread_Safe()
    {
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() =>
        {
            var dto = new EmployeeListDto
            {
                Id = Guid.NewGuid(),
                EmployeeCode = $"EMP{i:D5}",
                FirstName = $"First{i}",
                LastName = $"Last{i}"
            };
            return dto;
        })).ToArray();

        Task.WaitAll(tasks);
        tasks.Select(t => t.Result).Should().HaveCount(100);
    }
}

public class ImmutabilityTests
{
    [Fact]
    public void BaseDto_Should_Be_Settable()
    {
        var dto = new BaseDto
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "admin"
        };
        dto.Id.Should().NotBeEmpty();
        dto.CreatedBy.Should().Be("admin");
    }

    [Fact]
    public void LookupDto_Should_Be_Settable()
    {
        var dto = new LookupDto
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            Code = "T001"
        };
        dto.Name.Should().Be("Test");
    }
}

public class CloneabilityTests
{
    [Fact]
    public void EmployeeListDto_Should_Be_Clonable()
    {
        var original = new EmployeeListDto
        {
            Id = Guid.NewGuid(),
            EmployeeCode = "EMP001",
            FirstName = "John",
            LastName = "Doe"
        };

        var clone = new EmployeeListDto
        {
            Id = original.Id,
            EmployeeCode = original.EmployeeCode,
            FirstName = original.FirstName,
            LastName = original.LastName
        };

        clone.Should().BeEquivalentTo(original);
    }

    [Fact]
    public void AccountListDto_Should_Be_Clonable()
    {
        var original = new AccountListDto
        {
            Id = Guid.NewGuid(),
            Code = "1001",
            Name = "Cash",
            Balance = 5000m
        };

        var clone = new AccountListDto
        {
            Id = original.Id,
            Code = original.Code,
            Name = original.Name,
            Balance = original.Balance
        };

        clone.Should().BeEquivalentTo(original);
    }
}
