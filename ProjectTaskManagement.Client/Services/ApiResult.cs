using System.Net;

namespace ProjectTaskManagement.Client.Services;

public class ApiResult
{
    public bool IsSuccess { get; init; }
    public HttpStatusCode StatusCode { get; init; }
    public string? ErrorMessage { get; init; }

    public static ApiResult Success(HttpStatusCode statusCode = HttpStatusCode.OK) => new()
    {
        IsSuccess = true,
        StatusCode = statusCode
    };

    public static ApiResult Failure(HttpStatusCode statusCode, string errorMessage) => new()
    {
        IsSuccess = false,
        StatusCode = statusCode,
        ErrorMessage = errorMessage
    };
}

public class ApiResult<T> : ApiResult
{
    public T? Data { get; init; }

    public static ApiResult<T> Success(T? data, HttpStatusCode statusCode = HttpStatusCode.OK) => new()
    {
        IsSuccess = true,
        StatusCode = statusCode,
        Data = data
    };

    public new static ApiResult<T> Failure(HttpStatusCode statusCode, string errorMessage) => new()
    {
        IsSuccess = false,
        StatusCode = statusCode,
        ErrorMessage = errorMessage
    };
}
