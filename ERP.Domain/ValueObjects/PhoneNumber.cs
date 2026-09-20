using ERP.Domain.Common;
using ERP.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace ERP.Domain.ValueObjects;

public class PhoneNumber : ValueObject
{
    public string CountryCode { get; }
    public string Number { get; }
    public string FullNumber => $"{CountryCode}{Number}";
    private PhoneNumber(string countryCode, string number)
    {
        CountryCode = countryCode;
        Number = number;
    }
    public static PhoneNumber Create(string countryCode, string number)
    {
        if (string.IsNullOrWhiteSpace(countryCode)) throw new ValidationException("Country code is required.");
        if (string.IsNullOrWhiteSpace(number)) throw new ValidationException("Phone number is required.");
        if (!Regex.IsMatch(number, @"^\d{10}$")) throw new ValidationException("Invalid phone number format.");
        return new PhoneNumber(countryCode, number);
    }
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return CountryCode;
        yield return Number;
    }
    public override string ToString() => FullNumber;
}
