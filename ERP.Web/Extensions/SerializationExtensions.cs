using System.Text.Json;
using System.Text.Json.Serialization;

namespace ERP.Web.Extensions;

public static class SerializationExtensions
{
    private static readonly JsonSerializerOptions DefaultOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    private static readonly JsonSerializerOptions IndentedOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };

    public static string ToJson<T>(this T obj, bool indented = false)
    {
        var options = indented ? IndentedOptions : DefaultOptions;
        return JsonSerializer.Serialize(obj, options);
    }

    public static T? FromJson<T>(this string json)
    {
        return JsonSerializer.Deserialize<T>(json, DefaultOptions);
    }

    public static object? FromJson(this string json, Type type)
    {
        return JsonSerializer.Deserialize(json, type, DefaultOptions);
    }

    public static Dictionary<string, object?> ToDictionary<T>(this T obj) where T : class
    {
        var json = JsonSerializer.Serialize(obj, DefaultOptions);
        return JsonSerializer.Deserialize<Dictionary<string, object?>>(json, DefaultOptions) ?? new Dictionary<string, object?>();
    }
}

public static class CollectionExtensions
{
    public static IEnumerable<T> AsPaged<T>(this IEnumerable<T> source, int page, int pageSize, out int totalCount)
    {
        totalCount = source.Count();
        return source.Skip((page - 1) * pageSize).Take(pageSize);
    }

    public static IEnumerable<List<T>> Chunk<T>(this IEnumerable<T> source, int chunkSize)
    {
        var list = source.ToList();
        for (int i = 0; i < list.Count; i += chunkSize)
        {
            yield return list.GetRange(i, Math.Min(chunkSize, list.Count - i));
        }
    }

    public static IEnumerable<T> DistinctBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
    {
        var seen = new HashSet<TKey>();
        return source.Where(item => seen.Add(keySelector(item)));
    }

    public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T?> source) where T : class
    {
        return source.Where(item => item is not null)!;
    }

    public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
    {
        foreach (var item in source)
        {
            action(item);
        }
    }
}

public static class StringExtensions
{
    public static bool IsNullOrEmpty(this string? str) => string.IsNullOrEmpty(str);

    public static bool IsNotNullOrEmpty(this string? str) => !string.IsNullOrEmpty(str);

    public static string OrDefault(this string? str, string defaultValue) => string.IsNullOrEmpty(str) ? defaultValue : str;

    public static string ToPascalCase(this string str)
    {
        return string.Concat(str.Split(new[] { '_', '-', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => char.ToUpper(word[0]) + word[1..].ToLower()));
    }

    public static string ToSnakeCase(this string str)
    {
        return string.Concat(str.Select((c, i) =>
            i > 0 && (char.IsUpper(c) || char.IsDigit(c)) ? "_" + char.ToLower(c) : char.ToLower(c).ToString()));
    }

    public static bool IsValidEmail(this string str)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(str);
            return addr.Address == str;
        }
        catch
        {
            return false;
        }
    }

    public static string RemoveSpecialCharacters(this string str)
    {
        return new string(str.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray());
    }
}
