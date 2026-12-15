using ProjectTaskManagement.Services.DTOs.Users;

namespace ProjectTaskManagement.Services.Interfaces;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<UserDto> CreateUserAsync(CreateUserRequestDto request, CancellationToken cancellationToken = default);
    Task<UserDto?> UpdateUserAsync(int id, int currentAdminId, UpdateUserRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeactivateUserAsync(int id, int currentAdminId, CancellationToken cancellationToken = default);
}
