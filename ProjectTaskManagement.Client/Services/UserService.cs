using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public interface IUserService
{
    Task<ApiResult<IReadOnlyList<UserProfileModel>>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<ApiResult<IReadOnlyList<UserProfileModel>>> GetEmployeesAsync(CancellationToken cancellationToken = default);
    Task<ApiResult<UserProfileModel>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<CreateUserResultModel>> CreateUserAsync(CreateUserModel request, CancellationToken cancellationToken = default);
    Task<ApiResult<UserProfileModel>> UpdateUserAsync(int id, UpdateUserModel request, CancellationToken cancellationToken = default);
    Task<ApiResult> DeactivateUserAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult> DeactivateUserWithOptionsAsync(int id, DeactivateUserOptionsModel options, CancellationToken cancellationToken = default);
}

public class UserService : IUserService
{
    private readonly ApiClient _apiClient;

    public UserService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<IReadOnlyList<UserProfileModel>>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<IReadOnlyList<UserProfileModel>>("api/users", cancellationToken);
    }

    public Task<ApiResult<IReadOnlyList<UserProfileModel>>> GetEmployeesAsync(CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<IReadOnlyList<UserProfileModel>>("api/users/employees", cancellationToken);
    }

    public Task<ApiResult<UserProfileModel>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<UserProfileModel>($"api/users/{id}", cancellationToken);
    }

    public Task<ApiResult<CreateUserResultModel>> CreateUserAsync(
        CreateUserModel request,
        CancellationToken cancellationToken = default)
    {
        var payload = new CreateUserModel
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Role = request.Role,
            TemporaryPassword = string.IsNullOrWhiteSpace(request.TemporaryPassword)
                ? null
                : request.TemporaryPassword
        };

        return _apiClient.PostAsync<CreateUserModel, CreateUserResultModel>("api/users", payload, cancellationToken);
    }

    public Task<ApiResult<UserProfileModel>> UpdateUserAsync(
        int id,
        UpdateUserModel request,
        CancellationToken cancellationToken = default)
    {
        var payload = new UpdateUserModel
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Role = request.Role,
            IsActive = request.IsActive
        };

        return _apiClient.PutAsync<UpdateUserModel, UserProfileModel>($"api/users/{id}", payload, cancellationToken);
    }

    public Task<ApiResult> DeactivateUserAsync(int id, CancellationToken cancellationToken = default)
    {
        return _apiClient.DeleteAsync($"api/users/{id}", cancellationToken);
    }

    public async Task<ApiResult> DeactivateUserWithOptionsAsync(
        int id,
        DeactivateUserOptionsModel options,
        CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.PostAsync<DeactivateUserOptionsModel, object>($"api/users/{id}/deactivate", options, cancellationToken);
        return result.IsSuccess
            ? ApiResult.Success(result.StatusCode)
            : ApiResult.Failure(result.StatusCode, result.ErrorMessage ?? "Unable to deactivate user.");
    }
}
