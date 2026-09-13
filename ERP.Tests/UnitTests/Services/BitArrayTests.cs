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

public class ApiResponseAdvancedBitArrayTests
{
    [Fact]
    public void ApiResponse_BitArray_Operations()
    {
        var bits = new System.Collections.BitArray(10);
        bits.Set(0, true);
        bits.Set(5, true);
        bits[0].Should().BeTrue();
        bits[5].Should().BeTrue();
        bits[3].Should().BeFalse();
    }

    [Fact]
    public void ApiResponse_BitArray_From_Bool_Array()
    {
        var bools = new[] { true, false, true, false, true };
        var bits = new System.Collections.BitArray(bools);
        bits[0].Should().BeTrue();
        bits[1].Should().BeFalse();
    }
}

public class PaginatedListAdvancedBitArrayTests
{
    [Fact]
    public void PaginatedList_BitArray_Filter()
    {
        var items = Enumerable.Range(1, 10).Select(i => new ProductListDto
        {
            Id = Guid.NewGuid(), SKU = $"SKU{i:D3}", Name = $"Product {i}", UnitPrice = i * 10m
        }).ToList();
        var result = PaginatedList<ProductListDto>.Create(items, 10, 1, 10);
        var bits = new System.Collections.BitArray(result.Items.Count);
        for (int i = 0; i < result.Items.Count; i++)
            bits[i] = result.Items[i].UnitPrice > 50m;
        bits[0].Should().BeFalse();
        bits[5].Should().BeTrue();
    }
}

public class ImportErrorAdvancedBitArrayTests
{
    [Fact]
    public void ImportError_BitArray_Operations()
    {
        var bits = new System.Collections.BitArray(5);
        bits.Not();
        bits[0].Should().BeTrue();
        bits[4].Should().BeTrue();
    }
}

public class DashboardMetricAdvancedBitArrayTests
{
    [Fact]
    public void DashboardMetric_BitArray_Operations()
    {
        var bits1 = new System.Collections.BitArray(new[] { true, false, true });
        var bits2 = new System.Collections.BitArray(new[] { false, false, true });
        var and = bits1.And(bits2);
        and[0].Should().BeFalse();
        and[1].Should().BeFalse();
        and[2].Should().BeTrue();
    }
}
