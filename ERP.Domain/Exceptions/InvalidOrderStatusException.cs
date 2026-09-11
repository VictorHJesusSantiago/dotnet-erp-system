using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class InvalidOrderStatusException : DomainException
{
    public InvalidOrderStatusException(string orderId, string currentStatus, string requiredStatus)
        : base($"Order '{orderId}' is in status '{currentStatus}' but requires '{requiredStatus}'.", "INVALID_ORDER_STATUS") { }
}
