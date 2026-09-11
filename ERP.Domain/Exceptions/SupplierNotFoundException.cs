using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class SupplierNotFoundException : DomainException
{
    public SupplierNotFoundException(string identifier)
        : base($"Supplier with identifier '{identifier}' was not found.", "SUPPLIER_NOT_FOUND") { }
}
