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

public class ApiResponseAdvancedValueTupleDeconstructionTests
{
    [Fact]
    public void ApiResponse_Deconstruction()
    {
        var response = ApiResponse<int>.Ok(42);
        var (success, data) = (response.Success, response.Data);
        success.Should().BeTrue();
        data.Should().Be(42);
    }
}

public class PaginatedListAdvancedValueTupleDeconstructionTests
{
    [Fact]
    public void PaginatedList_Deconstruction()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        var (totalCount, pageIndex, pageSize) = (result.TotalCount, result.PageIndex, result.PageSize);
        totalCount.Should().Be(5);
        pageIndex.Should().Be(1);
        pageSize.Should().Be(10);
    }
}

public class ImportErrorAdvancedValueTupleDeconstructionTests
{
    [Fact]
    public void ImportError_Deconstruction()
    {
        var error = new ImportError { RowNumber = 42, Column = "Email", Message = "Invalid" };
        var (row, column, message) = (error.RowNumber, error.Column, error.Message);
        row.Should().Be(42);
        column.Should().Be("Email");
        message.Should().Be("Invalid");
    }
}

public class DashboardMetricAdvancedValueTupleDeconstructionTests
{
    [Fact]
    public void DashboardMetric_Deconstruction()
    {
        var metric = new DashboardMetricDto { Title = "Revenue", Value = 100000m, Color = "green" };
        var (title, value, color) = (metric.Title, metric.Value, metric.Color);
        title.Should().Be("Revenue");
        value.Should().Be(100000m);
        color.Should().Be("green");
    }
}
