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

public class ApiResponseAdvancedYieldTests
{
    [Fact]
    public void ApiResponse_Yield_Return()
    {
        static IEnumerable<ApiResponse<int>> Generate(int count)
        {
            for (int i = 1; i <= count; i++)
                yield return ApiResponse<int>.Ok(i * 10);
        }
        var responses = Generate(5).ToList();
        responses.Should().HaveCount(5);
        responses[0].Data.Should().Be(10);
        responses[4].Data.Should().Be(50);
    }

    [Fact]
    public void ApiResponse_Yield_Break()
    {
        static IEnumerable<ApiResponse<int>> GenerateUntil(int max)
        {
            for (int i = 1; i <= 100; i++)
            {
                if (i > max) yield break;
                yield return ApiResponse<int>.Ok(i);
            }
        }
        var responses = GenerateUntil(5).ToList();
        responses.Should().HaveCount(5);
    }
}

public class PaginatedListAdvancedYieldTests
{
    [Fact]
    public void PaginatedList_Yield_Return()
    {
        static IEnumerable<ProductListDto> Generate(int count)
        {
            for (int i = 1; i <= count; i++)
                yield return new ProductListDto { Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m };
        }
        var items = Generate(20).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 20, 1, 10);
        result.Items.Should().HaveCount(20);
    }
}

public class ImportErrorAdvancedYieldTests
{
    [Fact]
    public void ImportError_Yield_Return()
    {
        static IEnumerable<ImportError> Generate(int count)
        {
            for (int i = 1; i <= count; i++)
                yield return new ImportError { RowNumber = i * 10, Message = $"Error {i}" };
        }
        var errors = Generate(10).ToList();
        errors.Should().HaveCount(10);
    }
}

public class DashboardMetricAdvancedYieldTests
{
    [Fact]
    public void DashboardMetric_Yield_Return()
    {
        static IEnumerable<DashboardMetricDto> Generate(int count)
        {
            for (int i = 1; i <= count; i++)
                yield return new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m };
        }
        var metrics = Generate(15).ToList();
        metrics.Should().HaveCount(15);
    }
}
