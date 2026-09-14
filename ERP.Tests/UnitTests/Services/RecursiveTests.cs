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

public class ApiResponseAdvancedRecursiveTests
{
    [Fact]
    public void ApiResponse_Fibonacci()
    {
        static int Fibonacci(int n) => n <= 1 ? n : Fibonacci(n - 1) + Fibonacci(n - 2);
        var responses = Enumerable.Range(0, 10).Select(i => ApiResponse<int>.Ok(Fibonacci(i))).ToList();
        responses[0].Data.Should().Be(0);
        responses[1].Data.Should().Be(1);
        responses[9].Data.Should().Be(34);
    }

    [Fact]
    public void ApiResponse_Factorial()
    {
        static long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<long>.Ok(Factorial(i))).ToList();
        responses[0].Data.Should().Be(1);
        responses[4].Data.Should().Be(120);
    }
}

public class PaginatedListAdvancedRecursiveTests
{
    [Fact]
    public void PaginatedList_Fibonacci()
    {
        static int Fibonacci(int n) => n <= 1 ? n : Fibonacci(n - 1) + Fibonacci(n - 2);
        var items = Enumerable.Range(0, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Fib({i})", UnitPrice = Fibonacci(i) * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        result.Items[9].UnitPrice.Should().Be(340m);
    }
}

public class ImportErrorAdvancedRecursiveTests
{
    [Fact]
    public void ImportError_Fibonacci()
    {
        static int Fibonacci(int n) => n <= 1 ? n : Fibonacci(n - 1) + Fibonacci(n - 2);
        var errors = Enumerable.Range(0, 10).Select(i => new ImportError { RowNumber = Fibonacci(i), Message = $"Fib({i})" }).ToList();
        errors[9].RowNumber.Should().Be(34);
    }
}

public class DashboardMetricAdvancedRecursiveTests
{
    [Fact]
    public void DashboardMetric_Fibonacci()
    {
        static int Fibonacci(int n) => n <= 1 ? n : Fibonacci(n - 1) + Fibonacci(n - 2);
        var metrics = Enumerable.Range(0, 10).Select(i => new DashboardMetricDto { Title = $"Fib({i})", Value = Fibonacci(i) * 1000m }).ToList();
        metrics[9].Value.Should().Be(34000m);
    }
}
