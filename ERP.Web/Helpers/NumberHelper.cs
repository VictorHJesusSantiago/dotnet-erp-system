namespace ERP.Web.Helpers;

public class NumberHelper
{
    public static string ToWords(decimal number)
    {
        if (number == 0) return "Zero";

        if (number < 0) return "Negative " + ToWords(Math.Abs(number));

        var parts = number.ToString().Split('.');
        var wholeNumber = long.Parse(parts[0]);
        var result = WholeNumberToWords(wholeNumber);

        if (parts.Length > 1 && int.Parse(parts[1]) > 0)
        {
            result += " point " + DecimalPartToWords(parts[1]);
        }

        return result;
    }

    private static string WholeNumberToWords(long number)
    {
        if (number == 0) return "Zero";

        if (number < 0) return "Negative " + WholeNumberToWords(Math.Abs(number));

        string[] ones = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
            "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        string[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        string words = "";

        if (number >= 1000000000)
        {
            words += WholeNumberToWords(number / 1000000000) + " Billion ";
            number %= 1000000000;
        }
        if (number >= 1000000)
        {
            words += WholeNumberToWords(number / 1000000) + " Million ";
            number %= 1000000;
        }
        if (number >= 1000)
        {
            words += WholeNumberToWords(number / 1000) + " Thousand ";
            number %= 1000;
        }
        if (number >= 100)
        {
            words += ones[number / 100] + " Hundred ";
            number %= 100;
        }
        if (number >= 20)
        {
            words += tens[number / 10] + " ";
            number %= 10;
        }
        if (number > 0)
        {
            words += ones[number] + " ";
        }

        return words.Trim();
    }

    private static string DecimalPartToWords(string decimalPart)
    {
        var result = "";
        foreach (var c in decimalPart)
        {
            result += WholeNumberToWords(int.Parse(c.ToString())) + " ";
        }
        return result.Trim();
    }

    public static string FormatCurrency(decimal amount, string currencySymbol = "$")
    {
        return $"{currencySymbol}{amount:N2}";
    }

    public static string FormatNumber(decimal number, int decimalPlaces = 2)
    {
        return number.ToString($"N{decimalPlaces}");
    }

    public static string FormatPercentage(decimal value, int decimalPlaces = 1)
    {
        return $"{value.ToString($"F{decimalPlaces}")}%";
    }

    public static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;

        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }

        return $"{len:0.##} {sizes[order]}";
    }

    public static decimal CalculatePercentage(decimal value, decimal total)
    {
        if (total == 0) return 0;
        return (value / total) * 100;
    }

    public static decimal CalculateVAT(decimal amount, decimal vatRate = 0.15m)
    {
        return amount * vatRate;
    }

    public static decimal CalculateDiscount(decimal originalPrice, decimal discountPercentage)
    {
        return originalPrice * (discountPercentage / 100);
    }

    public static decimal CalculateCompoundInterest(decimal principal, decimal rate, int periods)
    {
        return principal * (decimal)Math.Pow((double)(1 + rate), periods);
    }

    public static decimal RoundToNearest(decimal value, decimal nearest)
    {
        return Math.Round(value / nearest) * nearest;
    }

    public static decimal CeilingToNearest(decimal value, decimal nearest)
    {
        return Math.Ceiling(value / nearest) * nearest;
    }

    public static decimal FloorToNearest(decimal value, decimal nearest)
    {
        return Math.Floor(value / nearest) * nearest;
    }
}
