namespace ERP.Domain.Constants;

public static class ValidationMessages
{
    public const string Required = "{PropertyName} is required.";
    public const string MaxLength = "{PropertyName} must not exceed {MaxLength} characters.";
    public const string MinLength = "{PropertyName} must be at least {MinLength} characters.";
    public const string Email = "{PropertyName} must be a valid email address.";
    public const string Phone = "{PropertyName} must be a valid phone number.";
    public const string GreaterThan = "{PropertyName} must be greater than {ComparisonValue}.";
    public const string GreaterThanOrEqualTo = "{PropertyName} must be greater than or equal to {ComparisonValue}.";
    public const string LessThan = "{PropertyName} must be less than {ComparisonValue}.";
    public const string LessThanOrEqualTo = "{PropertyName} must be less than or equal to {ComparisonValue}.";
    public const string Between = "{PropertyName} must be between {From} and {To}.";
    public const string MustBeTrue = "{PropertyName} must be true.";
    public const string MustBeFalse = "{PropertyName} must be false.";
    public const string InvalidFormat = "{PropertyName} has an invalid format.";
    public const string NotFound = "{PropertyName} not found.";
    public const string AlreadyExists = "{PropertyName} already exists.";
    public const string UniqueViolation = "{PropertyName} must be unique.";
    public const string InvalidDate = "{PropertyName} must be a valid date.";
    public const string FutureDate = "{PropertyName} cannot be a future date.";
    public const string PastDate = "{PropertyName} cannot be a past date.";
    public const string DateRangeInvalid = "End date must be after start date.";
    public const string InvalidEnum = "{PropertyName} has an invalid value.";
    public const string PasswordMismatch = "Passwords do not match.";
    public const string WeakPassword = "Password is too weak.";
    public const string InvalidCredentials = "Invalid credentials.";
    public const string AccountLocked = "Account is locked.";
    public const string TokenExpired = "Token has expired.";
    public const string InsufficientPermissions = "Insufficient permissions.";
}
