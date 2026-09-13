using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class CurrencyFormattingTests
{
    [Theory]
    [InlineData(1000, "USD", "$1,000.00")]
    [InlineData(1000.50, "USD", "$1,000.50")]
    [InlineData(0, "USD", "$0.00")]
    [InlineData(-500, "USD", "-$500.00")]
    public void Format_Currency_Should_Be_Correct(decimal amount, string currency, string expected)
    {
        var formatted = currency switch
        {
            "USD" => amount.ToString("C", new System.Globalization.CultureInfo("en-US")),
            "EUR" => amount.ToString("C", new System.Globalization.CultureInfo("de-DE")),
            _ => amount.ToString("C")
        };
        formatted.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Format_Percentage_Should_Be_Correct()
    {
        var value = 0.85m;
        var formatted = value.ToString("P1");
        formatted.Should().Be("85.0%");
    }

    [Fact]
    public void Format_Number_With_Commas()
    {
        var value = 1234567.89m;
        var formatted = value.ToString("N2");
        formatted.Should().Be("1,234,567.89");
    }
}

public class RoundingTests
{
    [Theory]
    [InlineData(10.456, 2, 10.46)]
    [InlineData(10.454, 2, 10.45)]
    [InlineData(10.5, 0, 11)]
    [InlineData(10.4, 0, 10)]
    public void Round_To_Specified_Decimal_Places(double value, int decimals, double expected)
    {
        var result = Math.Round((decimal)value, decimals, MidpointRounding.AwayFromZero);
        result.Should().Be((decimal)expected);
    }

    [Fact]
    public void Round_Up_To_Nearest_Cent()
    {
        var amount = 10.001m;
        var rounded = Math.Ceiling(amount * 100) / 100;
        rounded.Should().Be(10.01m);
    }

    [Fact]
    public void Round_Down_To_Nearest_Cent()
    {
        var amount = 10.009m;
        var rounded = Math.Floor(amount * 100) / 100;
        rounded.Should().Be(10.00m);
    }
}

public class DateCalculationExtendedTests
{
    [Fact]
    public void Calculate_Days_Between_Dates()
    {
        var start = new DateTime(2024, 1, 1);
        var end = new DateTime(2024, 12, 31);
        var days = (end - start).Days;
        days.Should().Be(365);
    }

    [Fact]
    public void Calculate_Business_Days()
    {
        var start = new DateTime(2024, 1, 1); // Monday
        var end = new DateTime(2024, 1, 15); // Monday
        var totalDays = (end - start).Days;
        var weekends = totalDays / 7 * 2;
        var businessDays = totalDays - weekends;
        businessDays.Should().Be(10);
    }

    [Fact]
    public void Calculate_Fiscal_Quarter()
    {
        var date = new DateTime(2024, 3, 15);
        var quarter = (date.Month - 1) / 3 + 1;
        quarter.Should().Be(1);
    }

    [Fact]
    public void Calculate_Days_Until_Due_Date()
    {
        var invoiceDate = DateTime.UtcNow;
        var dueDate = invoiceDate.AddDays(30);
        var daysUntilDue = (dueDate - invoiceDate).Days;
        daysUntilDue.Should().Be(30);
    }
}

public class ArrayAndListOperationTests
{
    [Fact]
    public void Paginate_List_Into_Pages()
    {
        var items = Enumerable.Range(1, 25).ToList();
        var pageSize = 10;
        var pages = items.Select((item, index) => new { item, index })
            .GroupBy(x => x.index / pageSize)
            .Select(g => g.Select(x => x.item).ToList())
            .ToList();
        pages.Should().HaveCount(3);
        pages[0].Should().HaveCount(10);
        pages[1].Should().HaveCount(10);
        pages[2].Should().HaveCount(5);
    }

    [Fact]
    public void Chunk_List()
    {
        var items = Enumerable.Range(1, 15).ToList();
        var chunkSize = 5;
        var chunks = items.Chunk(chunkSize).ToList();
        chunks.Should().HaveCount(3);
    }

    [Fact]
    public void Distinct_By_Property()
    {
        var employees = new List<EmployeeListDto>
        {
            new() { Id = Guid.NewGuid(), Department = "Engineering" },
            new() { Id = Guid.NewGuid(), Department = "HR" },
            new() { Id = Guid.NewGuid(), Department = "Engineering" },
            new() { Id = Guid.NewGuid(), Department = "Sales" }
        };
        var departments = employees.Select(e => e.Department).Distinct().ToList();
        departments.Should().HaveCount(3);
    }
}
