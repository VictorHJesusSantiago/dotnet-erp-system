using System.Globalization;
using System.Text;
using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.Export;

public class ExportService : IExportService
{
    private readonly ILogger<ExportService> _logger;

    public ExportService(ILogger<ExportService> logger)
    {
        _logger = logger;
    }

    public async Task<byte[]> ExportToCsvAsync<T>(IEnumerable<T> data, Dictionary<string, Func<T, object>> columns, CancellationToken cancellationToken = default)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", columns.Keys.Select(k => EscapeCsv(k))));

        foreach (var item in data)
        {
            var values = columns.Values.Select(v => EscapeCsv(v(item)?.ToString() ?? ""));
            sb.AppendLine(string.Join(",", values));
        }

        _logger.LogInformation("Exported {Count} records to CSV", data.Count());
        return await Task.FromResult(Encoding.UTF8.GetBytes(sb.ToString()));
    }

    public async Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data, Dictionary<string, Func<T, object>> columns, string sheetName = "Sheet1", CancellationToken cancellationToken = default)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"<table><thead><tr>");
        foreach (var col in columns.Keys)
        {
            sb.Append($"<th>{col}</th>");
        }
        sb.AppendLine("</tr></thead><tbody>");

        foreach (var item in data)
        {
            sb.AppendLine("<tr>");
            foreach (var col in columns.Values)
            {
                sb.Append($"<td>{col(item)}</td>");
            }
            sb.AppendLine("</tr>");
        }
        sb.AppendLine("</tbody></table>");

        _logger.LogInformation("Exported {Count} records to Excel format", data.Count());
        return await Task.FromResult(Encoding.UTF8.GetBytes(sb.ToString()));
    }

    public async Task<byte[]> ExportToPdfAsync<T>(IEnumerable<T> data, Dictionary<string, Func<T, object>> columns, string title, CancellationToken cancellationToken = default)
    {
        var html = new StringBuilder();
        html.AppendLine("<!DOCTYPE html><html><head><style>table{border-collapse:collapse;width:100%}th,td{border:1px solid #ddd;padding:8px;text-align:left}th{background-color:#4CAF50;color:white}</style></head><body>");
        html.AppendLine($"<h1>{title}</h1>");
        html.AppendLine("<table><thead><tr>");

        foreach (var col in columns.Keys)
        {
            html.Append($"<th>{col}</th>");
        }
        html.AppendLine("</tr></thead><tbody>");

        foreach (var item in data)
        {
            html.AppendLine("<tr>");
            foreach (var col in columns.Values)
            {
                html.Append($"<td>{col(item)}</td>");
            }
            html.AppendLine("</tr>");
        }

        html.AppendLine("</tbody></table></body></html>");

        _logger.LogInformation("Exported {Count} records to PDF format", data.Count());
        return await Task.FromResult(Encoding.UTF8.GetBytes(html.ToString()));
    }

    public async Task<byte[]> ExportToXmlAsync<T>(IEnumerable<T> data, string rootElement, CancellationToken cancellationToken = default)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine($"<{rootElement}>");

        foreach (var item in data)
        {
            sb.AppendLine($"  <item>");
            foreach (var prop in typeof(T).GetProperties())
            {
                var value = prop.GetValue(item)?.ToString() ?? "";
                sb.AppendLine($"    <{prop.Name}>{EscapeXml(value)}</{prop.Name}>");
            }
            sb.AppendLine($"  </item>");
        }

        sb.AppendLine($"</{rootElement}>");

        _logger.LogInformation("Exported {Count} records to XML format", data.Count());
        return await Task.FromResult(Encoding.UTF8.GetBytes(sb.ToString()));
    }

    public async Task<byte[]> ExportToJsonAsync<T>(IEnumerable<T> data, CancellationToken cancellationToken = default)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(data, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        _logger.LogInformation("Exported {Count} records to JSON format", data.Count());
        return await Task.FromResult(Encoding.UTF8.GetBytes(json));
    }

    private static string EscapeCsv(object value)
    {
        var str = value?.ToString() ?? "";
        if (str.Contains(',') || str.Contains('"') || str.Contains('\n'))
        {
            return $"\"{str.Replace("\"", "\"\"")}\"";
        }
        return str;
    }

    private static string EscapeXml(string value)
    {
        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
    }
}
