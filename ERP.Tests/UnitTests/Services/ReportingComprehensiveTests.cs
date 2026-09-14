using ERP.Application.DTOs.Reporting;
using ERP.Application.DTOs.Common;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ReportTests
{
    [Fact]
    public void ReportDto_Should_Have_Correct_Fields()
    {
        var report = new ReportDto
        {
            Id = Guid.NewGuid(),
            ReportCode = "RPT001",
            Name = "Sales Summary",
            Description = "Monthly sales summary report",
            Category = "Sales",
            Type = "Summary",
            Parameters = new List<ReportParameterDto>
            {
                new ReportParameterDto { Name = "StartDate", Type = "Date", Required = true },
                new ReportParameterDto { Name = "EndDate", Type = "Date", Required = true },
                new ReportParameterDto { Name = "Department", Type = "String", Required = false }
            },
            IsScheduled = true,
            ScheduleCron = "0 0 1 * *",
            LastRunAt = DateTime.UtcNow.AddDays(-1),
            CreatedBy = "Admin",
            CreatedAt = DateTime.UtcNow
        };
        report.ReportCode.Should().Be("RPT001");
        report.Parameters.Should().HaveCount(3);
    }

    [Fact]
    public void ReportDto_Should_Support_Categories()
    {
        var categories = new[] { "Sales", "Finance", "Inventory", "HR", "Manufacturing", "CRM", "Custom" };
        foreach (var category in categories)
        {
            var dto = new ReportDto { Category = category };
            dto.Category.Should().Be(category);
        }
    }

    [Fact]
    public void ReportDto_Should_Support_Types()
    {
        var types = new[] { "Summary", "Detailed", "Comparison", "Trend", "Custom" };
        foreach (var type in types)
        {
            var dto = new ReportDto { Type = type };
            dto.Type.Should().Be(type);
        }
    }
}

public class ReportParameterTests
{
    [Fact]
    public void ReportParameterDto_Should_Have_Correct_Fields()
    {
        var param = new ReportParameterDto
        {
            Name = "StartDate",
            Type = "Date",
            Required = true,
            DefaultValue = DateTime.UtcNow.AddMonths(-1).ToString("yyyy-MM-dd"),
            MinValue = "2020-01-01",
            MaxValue = "2025-12-31",
            Options = new List<ReportParameterOptionDto>()
        };
        param.Name.Should().Be("StartDate");
        param.Required.Should().BeTrue();
    }

    [Fact]
    public void ReportParameterDto_Should_Support_Types()
    {
        var types = new[] { "String", "Int", "Decimal", "Date", "Boolean", "Enum" };
        foreach (var type in types)
        {
            var dto = new ReportParameterDto { Type = type };
            dto.Type.Should().Be(type);
        }
    }
}

public class ReportParameterOptionTests
{
    [Fact]
    public void ReportParameterOptionDto_Should_Have_Correct_Fields()
    {
        var option = new ReportParameterOptionDto
        {
            Value = "Engineering",
            Label = "Engineering Department"
        };
        option.Value.Should().Be("Engineering");
        option.Label.Should().Be("Engineering Department");
    }

    [Fact]
    public void ReportParameterOptionDto_Should_Support_Multiple_Options()
    {
        var options = new List<ReportParameterOptionDto>
        {
            new ReportParameterOptionDto { Value = "All", Label = "All Departments" },
            new ReportParameterOptionDto { Value = "Engineering", Label = "Engineering" },
            new ReportParameterOptionDto { Value = "Sales", Label = "Sales" },
            new ReportParameterOptionDto { Value = "HR", Label = "Human Resources" }
        };
        options.Should().HaveCount(4);
    }
}

public class ReportExecutionTests
{
    [Fact]
    public void ReportExecutionDto_Should_Have_Correct_Fields()
    {
        var execution = new ReportExecutionDto
        {
            Id = Guid.NewGuid(),
            ReportId = Guid.NewGuid(),
            ReportName = "Sales Summary",
            Parameters = new Dictionary<string, string> { { "StartDate", "2024-01-01" }, { "EndDate", "2024-01-31" } },
            Status = "Completed",
            StartedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow.AddSeconds(5),
            ResultUrl = "https://storage.example.com/reports/r001.xlsx",
            GeneratedBy = "John Doe"
        };
        execution.Status.Should().Be("Completed");
        execution.Parameters.Should().HaveCount(2);
    }

    [Fact]
    public void ReportExecutionDto_Should_Support_Various_Statuses()
    {
        var statuses = new[] { "Queued", "Running", "Completed", "Failed", "Cancelled" };
        foreach (var status in statuses)
        {
            var dto = new ReportExecutionDto { Status = status };
            dto.Status.Should().Be(status);
        }
    }
}

public class DashboardConfigurationTests
{
    [Fact]
    public void DashboardConfigurationDto_Should_Have_Correct_Fields()
    {
        var config = new DashboardConfigurationDto
        {
            Id = Guid.NewGuid(),
            Name = "Executive Dashboard",
            Description = "High-level executive view",
            IsDefault = true,
            IsShared = true,
            Layout = "grid",
            Widgets = new List<DashboardWidgetDto>
            {
                new DashboardWidgetDto { Type = "metric", Title = "Revenue", Position = 1 },
                new DashboardWidgetDto { Type = "chart", Title = "Sales Trend", Position = 2 },
                new DashboardWidgetDto { Type = "table", Title = "Top Products", Position = 3 }
            },
            CreatedBy = "Admin",
            CreatedAt = DateTime.UtcNow
        };
        config.Name.Should().Be("Executive Dashboard");
        config.Widgets.Should().HaveCount(3);
    }
}

public class DashboardWidgetTests
{
    [Fact]
    public void DashboardWidgetDto_Should_Have_Correct_Fields()
    {
        var widget = new DashboardWidgetDto
        {
            Id = Guid.NewGuid(),
            Type = "chart",
            Title = "Sales by Region",
            Position = 1,
            Width = 2,
            Height = 1,
            Configuration = new Dictionary<string, object> { { "chartType", "bar" }, { "dataSource", "sales" } }
        };
        widget.Type.Should().Be("chart");
        widget.Configuration.Should().ContainKey("chartType");
    }

    [Fact]
    public void DashboardWidgetDto_Should_Support_Widget_Types()
    {
        var types = new[] { "metric", "chart", "table", "list", "gauge", "map" };
        foreach (var type in types)
        {
            var dto = new DashboardWidgetDto { Type = type };
            dto.Type.Should().Be(type);
        }
    }
}
