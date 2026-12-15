using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Client.Models;

public enum UserRole
{
    Admin = 1,
    Manager = 2,
    Employee = 3
}

public class LoginModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(256, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 256 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(128, MinimumLength = 1, ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}

public class UserProfileModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public bool MustChangePassword { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LoginResultModel
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool MustChangePassword { get; set; }
    public UserProfileModel User { get; set; } = new();
}

public class AuthSessionModel
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool MustChangePassword { get; set; }
    public UserProfileModel User { get; set; } = new();
}
