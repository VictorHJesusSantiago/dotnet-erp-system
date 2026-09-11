using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class EmployeeNotFoundException : DomainException
{
    public EmployeeNotFoundException(string identifier)
        : base($"Employee with identifier '{identifier}' was not found.", "EMPLOYEE_NOT_FOUND") { }
}
