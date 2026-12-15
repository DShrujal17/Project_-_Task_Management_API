using System.Net;
using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public interface IAuthService
{
    Task<ApiResult<LoginResultModel>> LoginAsync(LoginModel request, CancellationToken cancellationToken = default);
    Task<ApiResult<MessageResponseModel>> ChangePasswordAsync(ChangePasswordModel request, CancellationToken cancellationToken = default);
    Task<ApiResult<UserProfileModel>> GetCurrentUserAsync(CancellationToken cancellationToken = default);
    Task<ApiResult<UserProfileModel>> UpdateCurrentUserProfileAsync(UpdateProfileModel request, CancellationToken cancellationToken = default);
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

    public async Task<ApiResult<MessageResponseModel>> ChangePasswordAsync(
        ChangePasswordModel request,
        CancellationToken cancellationToken = default)
    {
        var apiRequest = new ChangePasswordApiRequest
        {
            CurrentPassword = request.CurrentPassword,
            NewPassword = request.NewPassword
        };

        var result = await _apiClient.PostAsync<ChangePasswordApiRequest, MessageResponseModel>(
            "api/auth/change-password",
            apiRequest,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result;
        }

        // Clear the prior session (whose JWT claims still reflect first-login status) so the user gets a fresh token on next sign-in.
        await _authStateProvider.MarkUserLoggedOutAsync();
        return result;
    }

    public Task<ApiResult<UserProfileModel>> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<UserProfileModel>("api/auth/me", cancellationToken);
    }

    public async Task<ApiResult<UserProfileModel>> UpdateCurrentUserProfileAsync(
        UpdateProfileModel request,
        CancellationToken cancellationToken = default)
    {
        var payload = new UpdateProfileModel
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim()
        };

        var result = await _apiClient.PutAsync<UpdateProfileModel, UserProfileModel>(
            "api/auth/me",
            payload,
            cancellationToken);

        if (result.IsSuccess && result.Data is not null)
        {
            await _authStateProvider.UpdateCurrentUserAsync(result.Data);
        }

        return result;
    }

    public async Task LogoutAsync()
    {
        await _authStateProvider.MarkUserLoggedOutAsync();
    }
}
