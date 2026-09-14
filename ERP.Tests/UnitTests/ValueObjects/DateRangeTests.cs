using FluentAssertions;
using ERP.Domain.ValueObjects;
using Xunit;

namespace ERP.Tests.UnitTests.ValueObjects;

public class DateRangeTests
{
    [Fact]
    public void Should_Create_DateRange()
    {
        var start = new DateTime(2024, 1, 1);
        var end = new DateTime(2024, 12, 31);
        var range = new DateRange(start, end);
        range.Start.Should().Be(start);
        range.End.Should().Be(end);
    }

    [Fact]
    public void Should_Calculate_Duration()
    {
        var start = new DateTime(2024, 1, 1);
        var end = new DateTime(2024, 1, 31);
        var range = new DateRange(start, end);
        range.Duration.Should().Be(TimeSpan.FromDays(30));
    }

    [Fact]
    public void Should_Check_If_Date_Is_Within_Range()
    {
        var range = new DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        range.Contains(new DateTime(2024, 6, 15)).Should().BeTrue();
        range.Contains(new DateTime(2025, 1, 1)).Should().BeFalse();
    }

    [Fact]
    public void Should_Check_If_Range_Overlaps()
    {
        var range1 = new DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        var range2 = new DateRange(new DateTime(2024, 3, 1), new DateTime(2024, 9, 30));
        var range3 = new DateRange(new DateTime(2024, 7, 1), new DateTime(2024, 12, 31));

        range1.Overlaps(range2).Should().BeTrue();
        range1.Overlaps(range3).Should().BeFalse();
    }

    [Fact]
    public void Should_Create_New_Range_With_Different_Dates()
    {
        var range = new DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        var newRange = range.WithEnd(new DateTime(2024, 6, 30));
        newRange.End.Should().Be(new DateTime(2024, 6, 30));
        newRange.Start.Should().Be(range.Start);
    }

    [Fact]
    public void Should_Be_Equal_When_Same_Dates()
    {
        var range1 = new DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        var range2 = new DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        range1.Equals(range2).Should().BeTrue();
    }

    [Fact]
    public void Should_Not_Be_Equal_When_Different()
    {
        var range1 = new DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        var range2 = new DateRange(new DateTime(2024, 1, 1), new DateTime(2024, 6, 30));
        range1.Equals(range2).Should().BeFalse();
    }
}
