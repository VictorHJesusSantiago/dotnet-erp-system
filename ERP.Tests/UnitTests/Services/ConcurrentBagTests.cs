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

public class ApiResponseAdvancedConcurrentBagTests
{
    [Fact]
    public void ApiResponse_ConcurrentBag_Operations()
    {
        var bag = new System.Collections.Concurrent.ConcurrentBag<ApiResponse<int>>();
        Parallel.ForEach(Enumerable.Range(1, 100), i => bag.Add(ApiResponse<int>.Ok(i)));
        bag.Count.Should().Be(100);
    }
}

public class PaginatedListAdvancedConcurrentBagTests
{
    [Fact]
    public void PaginatedList_ConcurrentBag_Operations()
    {
        var bag = new System.Collections.Concurrent.ConcurrentBag<ProductListDto>();
        Parallel.ForEach(Enumerable.Range(1, 100), i => bag.Add(new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D4}", Name = $"Product {i}", UnitPrice = i * 10m
        }));
        bag.Count.Should().Be(100);
    }
}

public class ImportErrorAdvancedConcurrentBagTests
{
    [Fact]
    public void ImportError_ConcurrentBag_Operations()
    {
        var bag = new System.Collections.Concurrent.ConcurrentBag<ImportError>();
        Parallel.ForEach(Enumerable.Range(1, 100), i => bag.Add(new ImportError { RowNumber = i, Message = $"Error {i}" }));
        bag.Count.Should().Be(100);
    }
}

public class DashboardMetricAdvancedConcurrentBagTests
{
    [Fact]
    public void DashboardMetric_ConcurrentBag_Operations()
    {
        var bag = new System.Collections.Concurrent.ConcurrentBag<DashboardMetricDto>();
        Parallel.ForEach(Enumerable.Range(1, 100), i => bag.Add(new DashboardMetricDto { Title = $"Metric{i}", Value = i * 1000m }));
        bag.Count.Should().Be(100);
    }
}
