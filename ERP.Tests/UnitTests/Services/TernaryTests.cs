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

public class ApiResponseAdvancedTernaryTests
{
    [Fact]
    public void ApiResponse_Ternary_Filter()
    {
        var responses = Enumerable.Range(1, 10).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var categorized = responses.Select(r => r.Data > 5 ? "High" : "Low").ToList();
        categorized.Count(c => c == "High").Should().Be(5);
        categorized.Count(c => c == "Low").Should().Be(5);
    }
}

public class PaginatedListAdvancedTernaryTests
{
    [Fact]
    public void PaginatedList_Ternary_Filter()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var categorized = result.Items.Select(p => p.UnitPrice > 50m ? "Expensive" : "Affordable").ToList();
        categorized.Count(c => c == "Expensive").Should().Be(5);
    }
}

public class ImportErrorAdvancedTernaryTests
{
    [Fact]
    public void ImportError_Ternary_Filter()
    {
        var errors = Enumerable.Range(1, 10).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        var categorized = errors.Select(e => e.RowNumber > 50 ? "Critical" : "Warning").ToList();
        categorized.Count(c => c == "Critical").Should().Be(5);
    }
}

public class DashboardMetricAdvancedTernaryTests
{
    [Fact]
    public void DashboardMetric_Ternary_Filter()
    {
        var metrics = Enumerable.Range(1, 10).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        var categorized = metrics.Select(m => m.Value > 5000m ? "High" : "Low").ToList();
        categorized.Count(c => c == "High").Should().Be(5);
    }
}
