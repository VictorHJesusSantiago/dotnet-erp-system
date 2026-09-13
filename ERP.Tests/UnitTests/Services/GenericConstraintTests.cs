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

public class ApiResponseAdvancedGenericConstraintTests
{
    [Fact]
    public void ApiResponse_Generic_Constraint()
    {
        var responses = Enumerable.Range(1, 5).Select(i => ApiResponse<int>.Ok(i)).ToList();
        ProcessResponses(responses).Should().HaveCount(5);
    }

    private static List<int> ProcessResponses(List<ApiResponse<int>> responses)
    {
        return responses.Select(r => r.Data).ToList();
    }
}

public class PaginatedListAdvancedGenericConstraintTests
{
    [Fact]
    public void PaginatedList_Generic_Constraint()
    {
        var items = Enumerable.Range(1, 5).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 5, 1, 10);
        ProcessItems(result.Items).Should().HaveCount(5);
    }

    private static List<string> ProcessItems(List<ProductListDto> items)
    {
        return items.Select(i => i.SKU).ToList();
    }
}

public class ImportErrorAdvancedGenericConstraintTests
{
    [Fact]
    public void ImportError_Generic_Constraint()
    {
        var errors = Enumerable.Range(1, 5).Select(i => new ImportError { RowNumber = i * 10, Message = $"Error {i}" }).ToList();
        ProcessErrors(errors).Should().HaveCount(5);
    }

    private static List<int> ProcessErrors(List<ImportError> errors)
    {
        return errors.Select(e => e.RowNumber).ToList();
    }
}

public class DashboardMetricAdvancedGenericConstraintTests
{
    [Fact]
    public void DashboardMetric_Generic_Constraint()
    {
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        ProcessMetrics(metrics).Should().HaveCount(5);
    }

    private static List<decimal> ProcessMetrics(List<DashboardMetricDto> metrics)
    {
        return metrics.Select(m => m.Value).ToList();
    }
}
