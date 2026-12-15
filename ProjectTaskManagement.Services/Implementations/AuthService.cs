using ProjectTaskManagement.Core.Interfaces;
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

    public Task<bool> ChangePasswordAsync(
        int currentUserId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Password change will be implemented in a subsequent task.");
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
}
