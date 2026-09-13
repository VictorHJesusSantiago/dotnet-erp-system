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

public class ApiResponseAdvancedExceptTests
{
    [Fact]
    public void Except_ApiResponse()
    {
        var first = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var second = Enumerable.Range(3, 3).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var except = first.Except(second).ToList();
        except.Should().HaveCount(2);
        except[0].Data.Should().Be(1);
        except[1].Data.Should().Be(2);
    }
}

public class PaginatedListAdvancedExceptTests
{
    [Fact]
    public void Except_PaginatedList()
    {
        var items1 = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var items2 = Enumerable.Range(3, 3).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result1 = PaginatedList<ProductListDto>.Create(items1, 5, 1, 10);
        var result2 = PaginatedList<ProductListDto>.Create(items2, 3, 1, 10);
        var except = result1.Items.Except(result2.Items).ToList();
        except.Should().HaveCount(2);
    }
}

public class ImportErrorAdvancedExceptTests
{
    [Fact]
    public void Except_ImportError()
    {
        var first = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var second = Enumerable.Range(3, 3).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var except = first.Except(second).ToList();
        except.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedExceptTests
{
    [Fact]
    public void Except_DashboardMetric()
    {
        var first = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var second = Enumerable.Range(3, 3).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var except = first.Except(second).ToList();
        except.Should().HaveCount(2);
    }
}
