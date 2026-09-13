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

public class ApiResponseAdvancedCloneTests
{
    [Fact]
    public void ApiResponse_Can_Be_Cloned()
    {
        var original = ApiResponse<int>.Ok(42, "Test message");
        var clone = ApiResponse<int>.Ok(original.Data, original.Message);
        clone.Success.Should().Be(original.Success);
        clone.Data.Should().Be(original.Data);
        clone.Message.Should().Be(original.Message);
    }

    [Fact]
    public void ApiResponse_Complex_Can_Be_Cloned()
    {
        var original = ApiResponse<List<EmployeeListDto>>.Ok(new List<EmployeeListDto>
        {
            new() { Id = Guid.NewGuid(), EmployeeCode = "EMP001", FirstName = "John", LastName = "Doe" }
        });
        var clone = ApiResponse<List<EmployeeListDto>>.Ok(new List<EmployeeListDto>(original.Data));
        clone.Data.Should().HaveCount(1);
        clone.Data[0].EmployeeCode.Should().Be("EMP001");
    }
}

public class PaginatedListAdvancedCloneTests
{
    [Fact]
    public void PaginatedList_Can_Be_Cloned()
    {
        var original = PaginatedList<string>.Create(new List<string> { "a", "b", "c" }, 10, 1, 5);
        var clone = PaginatedList<string>.Create(new List<string>(original.Items), original.TotalCount, original.Page, original.PageSize);
        clone.Items.Should().HaveCount(3);
        clone.TotalCount.Should().Be(10);
    }

    [Fact]
    public void PaginatedList_Complex_Can_Be_Cloned()
    {
        var originalItems = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(),
            SKU = $"SKU{i:D3}",
            Name = $"Product {i}",
            UnitPrice = i * 10m
        }).ToList();
        var original = PaginatedList<ProductListDto>.Create(originalItems, 25, 1, 10);
        var cloneItems = original.Items.Select(i => new ProductListDto
        {
            Id = i.Id,
            SKU = i.SKU,
            Name = i.Name,
            UnitPrice = i.UnitPrice
        }).ToList();
        var clone = PaginatedList<ProductListDto>.Create(cloneItems, original.TotalCount, original.Page, original.PageSize);
        clone.Items.Should().HaveCount(5);
        clone.Items[0].SKU.Should().Be("SKU001");
    }
}

public class ChartDataAdvancedCloneTests
{
    [Fact]
    public void ChartData_Can_Be_Cloned()
    {
        var original = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2", "Q3", "Q4" },
            Datasets = new List<ChartDatasetDto>
            {
                new() { Label = "Revenue", Data = new List<decimal> { 100000, 120000, 115000, 150000 } }
            }
        };
        var clone = new ChartDataDto
        {
            Labels = new List<string>(original.Labels),
            Datasets = original.Datasets.Select(d => new ChartDatasetDto
            {
                Label = d.Label,
                Data = new List<decimal>(d.Data)
            }).ToList()
        };
        clone.Labels.Should().HaveCount(4);
        clone.Datasets.Should().HaveCount(1);
        clone.Datasets[0].Data.Should().HaveCount(4);
    }
}

public class ImportErrorAdvancedCloneTests
{
    [Fact]
    public void ImportError_Can_Be_Cloned()
    {
        var original = new ImportError
        {
            RowNumber = 42,
            Message = "Invalid data",
            Column = "Email",
            Value = "invalid-email"
        };
        var clone = new ImportError
        {
            RowNumber = original.RowNumber,
            Message = original.Message,
            Column = original.Column,
            Value = original.Value
        };
        clone.RowNumber.Should().Be(original.RowNumber);
        clone.Message.Should().Be(original.Message);
    }

    [Fact]
    public void ImportResult_Can_Be_Cloned()
    {
        var original = new ImportResult
        {
            TotalRows = 100,
            SuccessCount = 80,
            ErrorCount = 20,
            Errors = new List<ImportError>
            {
                new() { RowNumber = 1, Message = "Error 1" },
                new() { RowNumber = 2, Message = "Error 2" }
            }
        };
        var clone = new ImportResult
        {
            TotalRows = original.TotalRows,
            SuccessCount = original.SuccessCount,
            ErrorCount = original.ErrorCount,
            Errors = original.Errors.Select(e => new ImportError
            {
                RowNumber = e.RowNumber,
                Message = e.Message
            }).ToList()
        };
        clone.TotalRows.Should().Be(original.TotalRows);
        clone.Errors.Should().HaveCount(2);
    }
}

public class DashboardMetricAdvancedCloneTests
{
    [Fact]
    public void DashboardMetricDto_Can_Be_Cloned()
    {
        var original = new DashboardMetricDto
        {
            Title = "Revenue",
            Value = 1000000m,
            PreviousValue = 850000m,
            Icon = "dollar-sign",
            Color = "green"
        };
        var clone = new DashboardMetricDto
        {
            Title = original.Title,
            Value = original.Value,
            PreviousValue = original.PreviousValue,
            Icon = original.Icon,
            Color = original.Color
        };
        clone.Title.Should().Be(original.Title);
        clone.Value.Should().Be(original.Value);
    }
}
