using ERP.Domain.Common;
using ERP.Domain.Exceptions;

namespace ERP.Domain.ValueObjects;

public class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }
    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }
    public static Money Create(decimal amount, string currency = "USD")
    {
        if (amount < 0) throw new ValidationException("Amount cannot be negative.");
        if (string.IsNullOrWhiteSpace(currency)) throw new ValidationException("Currency is required.");
        return new Money(amount, currency);
    }
    public Money Add(Money other)
    {
        if (Currency != other.Currency) throw new ValidationException("Cannot add amounts in different currencies.");
        return new Money(Amount + other.Amount, Currency);
    }
    public Money Subtract(Money other)
    {
        if (Currency != other.Currency) throw new ValidationException("Cannot subtract amounts in different currencies.");
        return new Money(Amount - other.Amount, Currency);
    }
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
    public override string ToString() => $"{Amount:C} {Currency}";
}
