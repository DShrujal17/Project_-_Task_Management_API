using System.Net;
using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public interface IAuthService
{
    Task<ApiResult<LoginResultModel>> LoginAsync(LoginModel request, CancellationToken cancellationToken = default);
    Task LogoutAsync();
}

public class AuthService : IAuthService
{
    private readonly ApiClient _apiClient;
    private readonly JwtAuthenticationStateProvider _authStateProvider;

    public AuthService(
        ApiClient apiClient,
        JwtAuthenticationStateProvider authStateProvider)
    {
        _apiClient = apiClient;
        _authStateProvider = authStateProvider;
    }

    public async Task<ApiResult<LoginResultModel>> LoginAsync(
        LoginModel request,
        CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.PostAsync<LoginModel, LoginResultModel>(
            "api/auth/login",
            request,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result;
        }

        if (result.Data is null || string.IsNullOrWhiteSpace(result.Data.Token))
        {
            return ApiResult<LoginResultModel>.Failure(
                HttpStatusCode.InternalServerError,
                "Invalid login response received from the server.");
        }

        await _authStateProvider.MarkUserAuthenticatedAsync(result.Data);
        return result;
    }

    public async Task LogoutAsync()
    {
        await _authStateProvider.MarkUserLoggedOutAsync();
    }
}
