using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class ProductNotFoundException : DomainException
{
    public ProductNotFoundException(string identifier)
        : base($"Product with identifier '{identifier}' was not found.", "PRODUCT_NOT_FOUND") { }
}
