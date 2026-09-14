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

public class ApiResponseAdvancedRepeatTests
{
    [Fact]
    public void Repeat_ApiResponse()
    {
        var responses = Enumerable.Repeat(ApiResponse<int>.Ok(42), 5).ToList();
        responses.Should().HaveCount(5);
        responses.All(r => r.Data == 42).Should().BeTrue();
    }

    [Fact]
    public void Repeat_ApiResponse_Zero()
    {
        var responses = Enumerable.Repeat(ApiResponse<int>.Ok(42), 0).ToList();
        responses.Should().BeEmpty();
    }
}

public class PaginatedListAdvancedRepeatTests
{
    [Fact]
    public void Repeat_PaginatedList()
    {
        var item = new ProductListDto { Id = Guid.NewGuid(), SKU = "SKU001", Name = "Product A", UnitPrice = 10m };
        var repeated = Enumerable.Repeat(item, 5).ToList();
        repeated.Should().HaveCount(5);
        repeated.All(r => r.SKU == "SKU001").Should().BeTrue();
    }
}

public class ImportErrorAdvancedRepeatTests
{
    [Fact]
    public void Repeat_ImportError()
    {
        var error = new ImportError { RowNumber = 1, Message = "Repeated error" };
        var repeated = Enumerable.Repeat(error, 10).ToList();
        repeated.Should().HaveCount(10);
        repeated.All(e => e.Message == "Repeated error").Should().BeTrue();
    }
}

public class DashboardMetricAdvancedRepeatTests
{
    [Fact]
    public void Repeat_DashboardMetric()
    {
        var metric = new DashboardMetricDto { Title = "Default", Value = 0m };
        var repeated = Enumerable.Repeat(metric, 3).ToList();
        repeated.Should().HaveCount(3);
        repeated.All(m => m.Title == "Default").Should().BeTrue();
    }
}
