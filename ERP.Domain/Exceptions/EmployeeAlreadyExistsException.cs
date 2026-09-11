using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class EmployeeAlreadyExistsException : DomainException
{
    public EmployeeAlreadyExistsException(string employeeCode)
        : base($"Employee with code '{employeeCode}' already exists.", "EMPLOYEE_EXISTS") { }
}
