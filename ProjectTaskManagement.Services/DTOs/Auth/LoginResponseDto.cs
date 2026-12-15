using ProjectTaskManagement.Services.DTOs.Users;

namespace ProjectTaskManagement.Services.DTOs.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool MustChangePassword { get; set; }
    public UserDto User { get; set; } = null!;
}
