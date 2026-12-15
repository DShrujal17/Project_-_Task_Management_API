namespace ProjectTaskManagement.Services.Common;

public enum ServiceErrorType
{
    None = 0,
    Validation = 1,
    Forbidden = 2,
    NotFound = 3,
    Conflict = 4
}

public class ServiceResult
{
    public bool IsSuccess => ErrorType == ServiceErrorType.None;
    public ServiceErrorType ErrorType { get; init; }
    public string? ErrorMessage { get; init; }

    public static ServiceResult Success() => new() { ErrorType = ServiceErrorType.None };

    public static ServiceResult Fail(ServiceErrorType errorType, string errorMessage) => new()
    {
        ErrorType = errorType,
        ErrorMessage = errorMessage
    };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; init; }

    public static ServiceResult<T> Success(T data) => new()
    {
        ErrorType = ServiceErrorType.None,
        Data = data
    };

    public new static ServiceResult<T> Fail(ServiceErrorType errorType, string errorMessage) => new()
    {
        ErrorType = errorType,
        ErrorMessage = errorMessage
    };
}
