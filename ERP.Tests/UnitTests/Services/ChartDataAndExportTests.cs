using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class ChartDataTests
{
    [Fact]
    public void ChartDataDto_Should_Store_Various_Datasets()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Jan", "Feb", "Mar", "Apr" },
            Datasets = new List<ChartDatasetDto>
            {
                new ChartDatasetDto
                {
                    Label = "Revenue",
                    Data = new List<decimal> { 10000, 12000, 11000, 15000 },
                    BackgroundColor = "#3498db"
                },
                new ChartDatasetDto
                {
                    Label = "Expenses",
                    Data = new List<decimal> { 8000, 9000, 8500, 10000 },
                    BackgroundColor = "#e74c3c"
                }
            }
        };

        chart.Labels.Should().HaveCount(4);
        chart.Datasets.Should().HaveCount(2);
        chart.Datasets[0].Data.Should().HaveCount(4);
    }

    [Fact]
    public void ChartDatasetDto_Should_Handle_Empty_Data()
    {
        var dataset = new ChartDatasetDto
        {
            Label = "Empty",
            Data = new List<decimal>()
        };
        dataset.Data.Should().BeEmpty();
    }

    [Fact]
    public void ChartDataDto_Should_Handle_Single_Point()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Today" },
            Datasets = new List<ChartDatasetDto>
            {
                new ChartDatasetDto { Label = "Value", Data = new List<decimal> { 42 } }
            }
        };
        chart.Datasets[0].Data[0].Should().Be(42);
    }

    [Fact]
    public void ChartDataDto_Should_Handle_Negative_Values()
    {
        var chart = new ChartDataDto
        {
            Labels = new List<string> { "Q1", "Q2" },
            Datasets = new List<ChartDatasetDto>
            {
                new ChartDatasetDto { Label = "Profit", Data = new List<decimal> { 5000, -2000 } }
            }
        };
        chart.Datasets[0].Data[1].Should().BeNegative();
    }
}

public class ExportDataTests
{
    [Fact]
    public void ExportDataDto_Should_Store_Export_Info()
    {
        var export = new ExportDataDto
        {
            FileName = "report.xlsx",
            ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            FileSize = 1024,
            ExportDate = DateTime.UtcNow
        };
        export.FileName.Should().Be("report.xlsx");
        export.ContentType.Should().Contain("spreadsheet");
    }

    [Fact]
    public void ExportDataDto_Should_Handle_Large_File()
    {
        var export = new ExportDataDto
        {
            FileName = "large_data.xlsx",
            FileSize = 1024 * 1024 * 50
        };
        export.FileSize.Should().Be(52428800);
    }
}

public class DateRangeDtoTests
{
    [Fact]
    public void DateRangeDto_Should_Handle_Year_Range()
    {
        var dto = new DateRangeDto
        {
            StartDate = new DateTime(2024, 1, 1),
            EndDate = new DateTime(2024, 12, 31)
        };
        dto.EndDate.Should().BeAfter(dto.StartDate);
    }

    [Fact]
    public void DateRangeDto_Should_Handle_Month_Range()
    {
        var dto = new DateRangeDto
        {
            StartDate = new DateTime(2024, 1, 1),
            EndDate = new DateTime(2024, 1, 31)
        };
        dto.EndDate.Should().BeAfter(dto.StartDate);
    }

    [Fact]
    public void DateRangeDto_Should_Handle_Day_Range()
    {
        var dto = new DateRangeDto
        {
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddDays(7)
        };
        dto.EndDate.Should().BeAfter(dto.StartDate);
    }
}

public class NotificationDtoTests
{
    [Fact]
    public void NotificationDto_Should_Handle_Various_Types()
    {
        var types = new[] { "info", "warning", "error", "success" };
        foreach (var type in types)
        {
            var dto = new NotificationDto { Type = type };
            dto.Type.Should().Be(type);
        }
    }

    [Fact]
    public void NotificationDto_Should_Handle_Read_Status()
    {
        var dto = new NotificationDto
        {
            Title = "Test",
            Message = "Test message",
            IsRead = false,
            ReadAt = null
        };
        dto.IsRead.Should().BeFalse();
        dto.ReadAt.Should().BeNull();
    }
}
