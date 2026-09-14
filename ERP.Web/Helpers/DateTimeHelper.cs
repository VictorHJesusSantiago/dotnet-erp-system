namespace ERP.Web.Helpers;

public class DateTimeHelper
{
    public static DateTime ConvertToLocalTime(DateTime utcTime, string timeZoneId = "UTC")
    {
        try
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime, timeZone);
        }
        catch
        {
            return utcTime;
        }
    }

    public static DateTime ConvertToUtc(DateTime localTime, string timeZoneId = "UTC")
    {
        try
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            return TimeZoneInfo.ConvertTimeToUtc(localTime, timeZone);
        }
        catch
        {
            return localTime;
        }
    }

    public static string GetRelativeTime(DateTime dateTime)
    {
        var span = DateTime.UtcNow - dateTime;

        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} minutes ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} hours ago";
        if (span.TotalDays < 30) return $"{(int)span.TotalDays} days ago";
        if (span.TotalDays < 365) return $"{(int)(span.TotalDays / 30)} months ago";
        return $"{(int)(span.TotalDays / 365)} years ago";
    }

    public static string FormatDateRange(DateTime start, DateTime end)
    {
        if (start.Date == end.Date)
            return start.ToString("MMM dd, yyyy");

        if (start.Month == end.Month && start.Year == end.Year)
            return $"{start:MMM dd} - {end:dd, yyyy}";

        if (start.Year == end.Year)
            return $"{start:MMM dd} - {end:MMM dd, yyyy}";

        return $"{start:MMM dd, yyyy} - {end:MMM dd, yyyy}";
    }

    public static int CalculateBusinessDays(DateTime start, DateTime end)
    {
        int businessDays = 0;
        var current = start;

        while (current <= end)
        {
            if (current.DayOfWeek != DayOfWeek.Saturday && current.DayOfWeek != DayOfWeek.Sunday)
                businessDays++;
            current = current.AddDays(1);
        }

        return businessDays;
    }

    public static DateTime GetNextBusinessDay(DateTime date)
    {
        var next = date.AddDays(1);
        while (next.DayOfWeek == DayOfWeek.Saturday || next.DayOfWeek == DayOfWeek.Sunday)
            next = next.AddDays(1);
        return next;
    }

    public static DateTime GetPreviousBusinessDay(DateTime date)
    {
        var prev = date.AddDays(-1);
        while (prev.DayOfWeek == DayOfWeek.Saturday || prev.DayOfWeek == DayOfWeek.Sunday)
            prev = prev.AddDays(-1);
        return prev;
    }

    public static string GetFinancialYear(DateTime date, int startMonth = 4)
    {
        if (date.Month >= startMonth)
            return $"{date.Year}/{date.Year + 1}";
        return $"{date.Year - 1}/{date.Year}";
    }

    public static string GetQuarter(DateTime date)
    {
        var quarter = (date.Month - 1) / 3 + 1;
        return $"Q{quarter} {date.Year}";
    }
}
