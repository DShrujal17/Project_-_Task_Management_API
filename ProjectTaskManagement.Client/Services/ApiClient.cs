using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ProjectTaskManagement.Client.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResult<T>> GetAsync<T>(string uri, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync(uri, cancellationToken);
            return await ReadResponseAsync<T>(response, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Failure(HttpStatusCode.ServiceUnavailable, "Unable to reach the server. Please try again.");
        }
    }

    public async Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(
        string uri,
        TRequest payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(uri, payload, cancellationToken);
            return await ReadResponseAsync<TResponse>(response, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return ApiResult<TResponse>.Failure(HttpStatusCode.ServiceUnavailable, "Unable to reach the server. Please try again.");
        }
    }

    public async Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(
        string uri,
        TRequest payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.PutAsJsonAsync(uri, payload, cancellationToken);
            return await ReadResponseAsync<TResponse>(response, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return ApiResult<TResponse>.Failure(HttpStatusCode.ServiceUnavailable, "Unable to reach the server. Please try again.");
        }
    }

    public async Task<ApiResult> DeleteAsync(string uri, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync(uri, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                return ApiResult.Success(response.StatusCode);
            }

            var message = await ReadErrorMessageAsync(response, cancellationToken);
            return ApiResult.Failure(response.StatusCode, message);
        }
        catch (HttpRequestException)
        {
            return ApiResult.Failure(HttpStatusCode.ServiceUnavailable, "Unable to reach the server. Please try again.");
        }
    }

    private static async Task<ApiResult<T>> ReadResponseAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return ApiResult<T>.Success(default, response.StatusCode);
            }

            var data = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            return ApiResult<T>.Success(data, response.StatusCode);
        }

        var message = await ReadErrorMessageAsync(response, cancellationToken);
        return ApiResult<T>.Failure(response.StatusCode, message);
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return "Authentication is required or your session has expired.";
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            return "You do not have permission to perform this action.";
        }

        try
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!string.IsNullOrWhiteSpace(content))
            {
                using var doc = JsonDocument.Parse(content);
                if (doc.RootElement.TryGetProperty("message", out var msg) &&
                    msg.ValueKind == JsonValueKind.String)
                {
                    return msg.GetString() ?? "Request failed.";
                }

                if (doc.RootElement.TryGetProperty("title", out var title) &&
                    title.ValueKind == JsonValueKind.String)
                {
                    return title.GetString() ?? "Request failed.";
                }
            }
        }
        catch (JsonException)
        {
        }

        return $"Request failed with status {(int)response.StatusCode}.";
    }
}
