using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class SalesOrderNotFoundException : DomainException
{
    public SalesOrderNotFoundException(string identifier)
        : base($"Sales order with identifier '{identifier}' was not found.", "SALES_ORDER_NOT_FOUND") { }
}
