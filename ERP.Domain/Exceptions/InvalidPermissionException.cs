using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class InvalidPermissionException : DomainException
{
    public InvalidPermissionException(string action, string resource)
        : base($"Insufficient permissions for '{action}' on '{resource}'.", "INVALID_PERMISSION") { }
}
