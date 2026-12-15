namespace ProjectTaskManagement.Services.DTOs.Users;

public class CreateUserResponseDto
{
    public UserDto User { get; set; } = null!;
    public string TemporaryPassword { get; set; } = string.Empty;
}
