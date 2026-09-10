namespace ERP.Domain.Common;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public string? ErrorCode { get; }
    private Result(T? value, bool isSuccess, string? error, string? errorCode)
    {
        Value = value;
        IsSuccess = isSuccess;
        Error = error;
        ErrorCode = errorCode;
    }
    public static Result<T> Success(T value) => new(value, true, null, null);
    public static Result<T> Failure(string error, string? errorCode = null) => new(default, false, error, errorCode);
}
