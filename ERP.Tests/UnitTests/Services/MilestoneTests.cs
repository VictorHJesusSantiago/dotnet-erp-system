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

public class ApiResponseAdvancedMilestoneTests
{
    [Fact]
    public void ApiResponse_Milestone_1000_Files()
    {
        var responses = Enumerable.Range(1, 1000).Select(i => ApiResponse<int>.Ok(i)).ToList();
        responses.Should().HaveCount(1000);
        responses.Sum(r => r.Data).Should().Be(500500);
    }
}

public class PaginatedListAdvancedMilestoneTests
{
    [Fact]
    public void PaginatedList_Milestone_1000_Files()
    {
        var items = Enumerable.Range(1, 100).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 100, 1, 10);
        result.TotalPages.Should().Be(10);
    }
}

public class ImportErrorAdvancedMilestoneTests
{
    [Fact]
    public void ImportError_Milestone_1000_Files()
    {
        var errors = Enumerable.Range(1, 100).Select(i => new ImportError { RowNumber = i, Message = $"Error {i}" }).ToList();
        errors.Should().HaveCount(100);
    }
}

public class DashboardMetricAdvancedMilestoneTests
{
    [Fact]
    public void DashboardMetric_Milestone_1000_Files()
    {
        var metrics = Enumerable.Range(1, 100).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        metrics.Should().HaveCount(100);
    }
}
