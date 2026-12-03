using Domain.Enums;

namespace Applications.Shared;

public record OperationResult(bool IsSuccess, string? Error = null, ErrorType ErrorType = ErrorType.NotFound)
{
    public static OperationResult Success() => new(true);
    public static OperationResult Failure(string error, ErrorType errorType) => new(false, error, errorType);
}

public record OperationResult<T>(bool IsSuccess, T? Data = default, string? Error = null, ErrorType ErrorType = ErrorType.NotFound) : OperationResult(IsSuccess, Error, ErrorType)
{
    public T? Value => Data;

    public static OperationResult<T> Success() => new(true);
    public static OperationResult<T> Success(T data) => new(true, Data: data);
    public static new OperationResult<T> Failure(string error, ErrorType errorType) => new(false, Error: error, ErrorType: errorType);
}
