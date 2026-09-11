using ERP.Domain.Common;

namespace ERP.Domain.Exceptions;

public class InsufficientBalanceException : DomainException
{
    public InsufficientBalanceException(string accountCode, decimal required, decimal available)
        : base($"Insufficient balance in account '{accountCode}'. Required: {required}, Available: {available}.", "INSUFFICIENT_BALANCE") { }
}
