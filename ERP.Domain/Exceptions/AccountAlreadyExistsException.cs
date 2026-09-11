using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class AccountAlreadyExistsException : DomainException
{
    public AccountAlreadyExistsException(string code)
        : base($"Account with code '{code}' already exists.", "ACCOUNT_EXISTS") { }
}
