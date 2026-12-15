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

public class ChangePasswordModel : IValidatableObject
{
    [Required(ErrorMessage = "Current password is required.")]
    [StringLength(128, MinimumLength = 1, ErrorMessage = "Current password is required.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "New password must be between 8 and 128 characters.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,128}$",
        ErrorMessage = "New password must include uppercase, lowercase, digit, and special character.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your new password.")]
    [Compare(nameof(NewPassword), ErrorMessage = "New password and confirmation password do not match.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(NewPassword) &&
            string.Equals(NewPassword, CurrentPassword, StringComparison.Ordinal))
        {
            yield return new ValidationResult(
                "New password must be different from the current password.",
                [nameof(NewPassword)]);
        }
    }
}

public class ChangePasswordApiRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class MessageResponseModel
{
    public string Message { get; set; } = string.Empty;
}

public class UpdateProfileModel
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(256, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 256 characters.")]
    public string Email { get; set; } = string.Empty;
}
