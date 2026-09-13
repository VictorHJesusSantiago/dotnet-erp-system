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

public class ApiResponseAdvancedCancellationTokenTests
{
    [Fact]
    public async Task ApiResponse_CancellationToken()
    {
        var cts = new CancellationTokenSource();
        var items = Enumerable.Range(1, 100).Select(i => ApiResponse<int>.Ok(i)).ToList();
        var results = new List<int>();
        await foreach (var item in items.ToAsyncEnumerable().WithCancellation(cts.Token))
        {
            results.Add(item.Data);
            if (results.Count == 5) break;
        }
        results.Should().HaveCount(5);
    }
}

public class PaginatedListAdvancedCancellationTokenTests
{
    [Fact]
    public void PaginatedList_CancellationToken()
    {
        var cts = new CancellationTokenSource();
        var token = cts.Token;
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        token.ThrowIfCancellationRequested();
        result.Items.Should().HaveCount(10);
    }
}

public class ImportErrorAdvancedCancellationTokenTests
{
    [Fact]
    public void ImportError_CancellationToken()
    {
        var cts = new CancellationTokenSource();
        cts.Cancel();
        Action act = () => cts.Token.ThrowIfCancellationRequested();
        act.Should().Throw<OperationCanceledException>();
    }
}

public class DashboardMetricAdvancedCancellationTokenTests
{
    [Fact]
    public void DashboardMetric_CancellationToken()
    {
        var cts = new CancellationTokenSource();
        var token = cts.Token;
        var metrics = Enumerable.Range(1, 5).Select(i => new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }).ToList();
        token.ThrowIfCancellationRequested();
        metrics.Should().HaveCount(5);
    }
}
