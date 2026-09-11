using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class AccountNotFoundException : DomainException
{
    public AccountNotFoundException(string identifier)
        : base($"Account with identifier '{identifier}' was not found.", "ACCOUNT_NOT_FOUND") { }
}
