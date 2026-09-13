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

public class ApiResponseAdvancedIntersectByTests
{
    [Fact]
    public void IntersectBy_ApiResponses()
    {
        var responses1 = Enumerable.Range(1, 5).Select(i => ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { EmployeeCode = $"EMP{i:D3}", FirstName = $"First{i}" })).ToList();
        var responses2 = Enumerable.Range(3, 3).Select(i => ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto { EmployeeCode = $"EMP{i:D3}", FirstName = $"First{i}" })).ToList();
        var intersect = responses1.IntersectBy(responses2.Select(r => r.Data.EmployeeCode), r => r.Data.EmployeeCode).ToList();
        intersect.Should().HaveCount(3);
    }
}

public class PaginatedListAdvancedIntersectByTests
{
    [Fact]
    public void IntersectBy_PaginatedList_Items()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(3, 3).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 3, 1, 10);
        var intersect = result1.Items.IntersectBy(result2.Items.Select(p => p.SKU), p => p.SKU).ToList();
        intersect.Should().HaveCount(3);
    }
}

public class ImportErrorAdvancedIntersectByTests
{
    [Fact]
    public void IntersectBy_ImportErrors()
    {
        var errors1 = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i, Column = $"Col{i}", Message = $"Error {i}" }).ToList();
        var errors2 = Enumerable.Range(3, 3).Select(i => new ImportError { RowNumber = i, Column = $"Col{i}", Message = $"Error {i}" }).ToList();
        var intersect = errors1.IntersectBy(errors2.Select(e => e.RowNumber), e => e.RowNumber).ToList();
        intersect.Should().HaveCount(3);
    }
}

public class DashboardMetricAdvancedIntersectByTests
{
    [Fact]
    public void IntersectBy_DashboardMetrics()
    {
        var metrics1 = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var metrics2 = Enumerable.Range(3, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var intersect = metrics1.IntersectBy(metrics2.Select(m => m.Title), m => m.Title).ToList();
        intersect.Should().HaveCount(3);
    }
}
