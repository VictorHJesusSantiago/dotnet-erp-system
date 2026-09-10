namespace ERP.Domain.Common;

public class ConcurrencyToken
{
    public byte[] Timestamp { get; set; } = Array.Empty<byte>();
    public static ConcurrencyToken New() => new();
}
