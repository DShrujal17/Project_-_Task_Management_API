using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Auth;
using ProjectTaskManagement.Services.DTOs.Users;
using ProjectTaskManagement.Services.Interfaces;
using ProjectTaskManagement.Services.Mappings;

namespace ProjectTaskManagement.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasherService passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !user.IsActive)
        {
            return null;
        }

        if (!_passwordHasher.VerifyPassword(user, user.PasswordHash, request.Password))
        {
            return null;
        }

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            MustChangePassword = user.MustChangePassword,
            User = user.ToDto()
        };
    }

    public async Task<bool> ChangePasswordAsync(
        int currentUserId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.NewPassword, request.CurrentPassword, StringComparison.Ordinal))
        {
            return false;
        }

        var user = await _userRepository.GetByIdForUpdateAsync(currentUserId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return false;
        }

        if (!_passwordHasher.VerifyPassword(user, user.PasswordHash, request.CurrentPassword))
        {
            return false;
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);
        user.MustChangePassword = false;

        await _userRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<UserDto?> GetCurrentUserAsync(
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(currentUserId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        return user.ToDto();
    }

    public async Task<ServiceResult<UserDto>> UpdateProfileAsync(
        int currentUserId,
        UpdateProfileRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdForUpdateAsync(currentUserId, cancellationToken);
        if (user is null)
        {
            return ServiceResult<UserDto>.Fail(ServiceErrorType.NotFound, "User not found.");
        }

        if (!user.IsActive)
        {
            return ServiceResult<UserDto>.Fail(ServiceErrorType.Forbidden, "User account is inactive.");
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (!string.Equals(user.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase) &&
            await _userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            return ServiceResult<UserDto>.Fail(ServiceErrorType.Conflict, "A user with this email already exists.");
        }

        user.FullName = request.FullName.Trim();
        user.Email = normalizedEmail;

        await _userRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult<UserDto>.Success(user.ToDto());
    }
}
