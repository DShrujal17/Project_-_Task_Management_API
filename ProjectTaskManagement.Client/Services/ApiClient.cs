using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ProjectTaskManagement.Client.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly AuthStorageService _authStorage;
    private readonly JwtAuthenticationStateProvider _authStateProvider;

    public ApiClient(
        HttpClient httpClient,
        AuthStorageService authStorage,
        JwtAuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _authStorage = authStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task<ApiResult<T>> GetAsync<T>(string uri, CancellationToken cancellationToken = default)
    {
        return await SendAsync<T>(HttpMethod.Get, uri, content: null, cancellationToken);
    }

    public async Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(
        string uri,
        TRequest payload,
        CancellationToken cancellationToken = default)
    {
        return await SendAsync<TResponse>(HttpMethod.Post, uri, JsonContent.Create(payload), cancellationToken);
    }

    public async Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(
        string uri,
        TRequest payload,
        CancellationToken cancellationToken = default)
    {
        return await SendAsync<TResponse>(HttpMethod.Put, uri, JsonContent.Create(payload), cancellationToken);
    }

    public async Task<ApiResult<TResponse>> PatchAsync<TRequest, TResponse>(
        string uri,
        TRequest payload,
        CancellationToken cancellationToken = default)
    {
        return await SendAsync<TResponse>(HttpMethod.Patch, uri, JsonContent.Create(payload), cancellationToken);
    }

    public async Task<ApiResult> DeleteAsync(string uri, CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = await CreateRequestAsync(HttpMethod.Delete, uri, content: null);
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return ApiResult.Success(response.StatusCode);
            }

            await HandleUnauthorizedIfSessionExpiredAsync(uri, response.StatusCode);
            var message = await ReadErrorMessageAsync(response, cancellationToken);
            return ApiResult.Failure(response.StatusCode, message);
        }
        catch (HttpRequestException)
        {
            return ApiResult.Failure(HttpStatusCode.ServiceUnavailable, "Unable to reach the server. Please check that the API is running and try again.");
        }
    }

    private async Task<ApiResult<T>> SendAsync<T>(
        HttpMethod method,
        string uri,
        HttpContent? content,
        CancellationToken cancellationToken)
    {
        try
        {
            using var request = await CreateRequestAsync(method, uri, content);
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return ApiResult<T>.Success(default, response.StatusCode);
                }

                var data = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
                return ApiResult<T>.Success(data, response.StatusCode);
            }

            await HandleUnauthorizedIfSessionExpiredAsync(uri, response.StatusCode);
            var message = await ReadErrorMessageAsync(response, cancellationToken);
            return ApiResult<T>.Failure(response.StatusCode, message);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Failure(HttpStatusCode.ServiceUnavailable, "Unable to reach the server. Please check that the API is running and try again.");
        }
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(
        HttpMethod method,
        string uri,
        HttpContent? content)
    {
        var request = new HttpRequestMessage(method, uri) { Content = content };

        if (!IsPublicAuthEndpoint(uri))
        {
            var session = await _authStorage.GetSessionAsync();
            if (session is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
            }
        }

        return request;
    }

    private async Task HandleUnauthorizedIfSessionExpiredAsync(string uri, HttpStatusCode statusCode)
    {
        if (statusCode == HttpStatusCode.Unauthorized && !IsPublicAuthEndpoint(uri))
        {
            await _authStateProvider.MarkUserLoggedOutAsync();
        }
    }

    private static bool IsPublicAuthEndpoint(string uri)
    {
        return uri.Contains("api/auth/login", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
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

                if (doc.RootElement.TryGetProperty("errors", out var errors) &&
                    errors.ValueKind == JsonValueKind.Object)
                {
                    foreach (var property in errors.EnumerateObject())
                    {
                        if (property.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in property.Value.EnumerateArray())
                            {
                                var validationMsg = item.GetString();
                                if (!string.IsNullOrWhiteSpace(validationMsg))
                                {
                                    return validationMsg;
                                }
                            }
                        }
                    }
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

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return "Invalid email or password, or your session has expired.";
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            return "You do not have permission to perform this action.";
        }

        return $"Request failed with status {(int)response.StatusCode}.";
    }
}
