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

public class ApiResponseAdvancedDictionaryConversionTests
{
    [Fact]
    public void ApiResponse_ToDictionary_Conversion()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<EmployeeListDto>.Ok(new EmployeeListDto
        {
            EmployeeCode = $"EMP{i:D3}",
            FirstName = $"Employee {i}"
        })).ToList();
        var dict = responses.ToDictionary(r => r.Data.EmployeeCode, r => r.Data.FirstName);
        dict.Should().HaveCount(5);
        dict["EMP003"].Should().Be("Employee 3");
    }
}

public class PaginatedListAdvancedDictionaryConversionTests
{
    [Fact]
    public void PaginatedList_ToDictionary_Conversion()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var dict = result.Items.ToDictionary(p => p.SKU, p => p.Name);
        dict.Should().HaveCount(10);
        dict["SKU005"].Should().Be("Product 5");
    }
}

public class ImportErrorAdvancedDictionaryConversionTests
{
    [Fact]
    public void ImportError_ToDictionary_Conversion()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError
        {
            RowNumber = i * 10,
            Column = $"Column{i}",
            Message = $"Error {i}"
        }).ToList();
        var dict = errors.ToDictionary(e => e.Column, e => e.Message);
        dict.Should().HaveCount(5);
        dict["Column3"].Should().Be("Error 3");
    }
}

public class DashboardMetricAdvancedDictionaryConversionTests
{
    [Fact]
    public void DashboardMetric_ToDictionary_Conversion()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var dict = metrics.ToDictionary(m => m.Title, m => m.Value);
        dict.Should().HaveCount(5);
        dict["Metric4"].Should().Be(4000m);
    }
}
