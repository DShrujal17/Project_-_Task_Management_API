using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Users;

namespace ProjectTaskManagement.Services.Interfaces;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<UserDto>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<CreateUserResponseDto>> CreateUserAsync(CreateUserRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserDto>> UpdateUserAsync(int id, int currentAdminId, UpdateUserRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeactivateUserAsync(int id, int currentAdminId, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeactivateUserWithOptionsAsync(int id, int currentAdminId, DeactivateUserOptionsDto options, CancellationToken cancellationToken = default);
}
