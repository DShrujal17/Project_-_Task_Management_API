using ProjectTaskManagement.Services.DTOs.Auth;
using ProjectTaskManagement.Services.DTOs.Users;

namespace ProjectTaskManagement.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> ChangePasswordAsync(int currentUserId, ChangePasswordRequestDto request, CancellationToken cancellationToken = default);
    Task<UserDto?> GetCurrentUserAsync(int currentUserId, CancellationToken cancellationToken = default);
}
