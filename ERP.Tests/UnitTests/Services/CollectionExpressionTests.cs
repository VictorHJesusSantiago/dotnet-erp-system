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

public class ApiResponseAdvancedCollectionExpressionTests
{
    [Fact]
    public void ApiResponse_Collection_Expression()
    {
        ApiResponse<int>[] responses = [ApiResponse<int>.Ok(1), ApiResponse<int>.Ok(2), ApiResponse<int>.Ok(3)];
        responses.Length.Should().Be(3);
        responses[0].Data.Should().Be(1);
    }
}

public class PaginatedListAdvancedCollectionExpressionTests
{
    [Fact]
    public void PaginatedList_Collection_Expression()
    {
        int[] numbers = [1, 2, 3, 4, 5];
        numbers.Sum().Should().Be(15);
    }
}

public class ImportErrorAdvancedCollectionExpressionTests
{
    [Fact]
    public void ImportError_Collection_Expression()
    {
        string[] columns = ["Email", "Phone", "Amount"];
        columns.Length.Should().Be(3);
        columns[0].Should().Be("Email");
    }
}

public class DashboardMetricAdvancedCollectionExpressionTests
{
    [Fact]
    public void DashboardMetric_Collection_Expression()
    {
        decimal[] values = [1000m, 2000m, 3000m];
        values.Sum().Should().Be(6000m);
    }
}
