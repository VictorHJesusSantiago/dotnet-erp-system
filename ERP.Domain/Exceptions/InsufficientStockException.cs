using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public InsufficientStockException(string productSku, decimal required, decimal available)
        : base($"Insufficient stock for product '{productSku}'. Required: {required}, Available: {available}.", "INSUFFICIENT_STOCK") { }
}
