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

public class ApiResponseAdvancedBlockingCollectionTests
{
    [Fact]
    public void ApiResponse_BlockingCollection_Operations()
    {
        using var collection = new System.Collections.Concurrent.BlockingCollection<ApiResponse<int>>(100);
        Parallel.ForEach(Enumerable.Range(1, 50), i => collection.Add(ApiResponse<int>.Ok(i)));
        collection.Count.Should().Be(50);
        collection.TryTake(out var result).Should().BeTrue();
    }
}

public class PaginatedListAdvancedBlockingCollectionTests
{
    [Fact]
    public void PaginatedList_BlockingCollection_Operations()
    {
        using var collection = new System.Collections.Concurrent.BlockingCollection<ProductListDto>(100);
        Parallel.ForEach(Enumerable.Range(1, 50), i => collection.Add(new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D4}", Name = $"Product {i}", UnitPrice = i * 10m
        }));
        collection.Count.Should().Be(50);
    }
}

public class ImportErrorAdvancedBlockingCollectionTests
{
    [Fact]
    public void ImportError_BlockingCollection_Operations()
    {
        using var collection = new System.Collections.Concurrent.BlockingCollection<ImportError>(100);
        Parallel.ForEach(Enumerable.Range(1, 50), i => collection.Add(new ImportError { RowNumber = i, Message = $"Error {i}" }));
        collection.Count.Should().Be(50);
    }
}

public class DashboardMetricAdvancedBlockingCollectionTests
{
    [Fact]
    public void DashboardMetric_BlockingCollection_Operations()
    {
        using var collection = new System.Collections.Concurrent.BlockingCollection<DashboardMetricDto>(100);
        Parallel.ForEach(Enumerable.Range(1, 50), i => collection.Add(new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }));
        collection.Count.Should().Be(50);
    }
}
