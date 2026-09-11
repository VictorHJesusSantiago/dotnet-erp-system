using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class CustomerNotFoundException : DomainException
{
    public CustomerNotFoundException(string identifier)
        : base($"Customer with identifier '{identifier}' was not found.", "CUSTOMER_NOT_FOUND") { }
}
