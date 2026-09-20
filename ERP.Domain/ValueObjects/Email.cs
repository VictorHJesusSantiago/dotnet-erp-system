using ERP.Domain.Common;
using ERP.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace ERP.Domain.ValueObjects;

public class Email : ValueObject
{
    public string Value { get; }
    private Email(string value) => Value = value;
    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ValidationException("Email is required.");
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new ValidationException("Invalid email format.");
        return new Email(email.ToLowerInvariant());
    }
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
    public override string ToString() => Value;
}
