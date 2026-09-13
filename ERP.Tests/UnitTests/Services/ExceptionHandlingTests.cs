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

public class ApiResponseAdvancedExceptionHandlingTests
{
    [Fact]
    public void ApiResponse_Exception_In_Select()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        Action act = () => responses.Select(r => r.Data / 0).ToList();
        act.Should().Throw<DivideByZeroException>();
    }

    [Fact]
    public void ApiResponse_TryCatch()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        int sum = 0;
        foreach (var r in responses)
        {
            try
            {
                sum += r.Data;
            }
            catch (Exception)
            {
                sum += 0;
            }
        }
        sum.Should().Be(15);
    }
}

public class PaginatedListAdvancedExceptionHandlingTests
{
    [Fact]
    public void PaginatedList_Exception_In_Select()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        Action act = () => result.Items.Select(p => int.Parse("not a number")).ToList();
        act.Should().Throw<FormatException>();
    }
}

public class ImportErrorAdvancedExceptionHandlingTests
{
    [Fact]
    public void ImportError_Exception_In_Select()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        Action act = () => errors.Select(e => int.Parse("invalid")).ToList();
        act.Should().Throw<FormatException>();
    }
}

public class DashboardMetricAdvancedExceptionHandlingTests
{
    [Fact]
    public void DashboardMetric_Exception_In_Select()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        Action act = () => metrics.Select(m => throw new InvalidOperationException("Test")).ToList();
        act.Should().Throw<InvalidOperationException>();
    }
}
