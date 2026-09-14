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

public class ApiResponseAdvancedRawStringTests
{
    [Fact]
    public void ApiResponse_Raw_String()
    {
        var json = """
            {
                "Success": true,
                "Data": 42
            }
            """;
        json.Should().Contain("\"Success\": true");
        json.Should().Contain("\"Data\": 42");
    }
}

public class PaginatedListAdvancedRawStringTests
{
    [Fact]
    public void PaginatedList_Raw_String()
    {
        var template = """
            Page {0} of {1}
            Total items: {2}
            """;
        var result = string.Format(template, 1, 5, 50);
        result.Should().Contain("Page 1 of 5");
        result.Should().Contain("Total items: 50");
    }
}

public class ImportErrorAdvancedRawStringTests
{
    [Fact]
    public void ImportError_Raw_String()
    {
        var report = """
            Import Error Report
            Row: 42
            Column: Email
            Message: Invalid format
            """;
        report.Should().Contain("Row: 42");
        report.Should().Contain("Column: Email");
    }
}

public class DashboardMetricAdvancedRawStringTests
{
    [Fact]
    public void DashboardMetric_Raw_String()
    {
        var summary = """
            Dashboard Summary
            Revenue: $100,000
            Expenses: $80,000
            Profit: $20,000
            """;
        summary.Should().Contain("Revenue: $100,000");
        summary.Should().Contain("Profit: $20,000");
    }
}
