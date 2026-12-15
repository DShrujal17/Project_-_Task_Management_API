using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Services.DTOs.Auth;

public class ChangePasswordRequestDto : IValidatableObject
{
    [Required]
    [StringLength(128, MinimumLength = 1)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "New password must be between 8 and 128 characters.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,128}$",
        ErrorMessage = "New password must include uppercase, lowercase, digit, and special character.")]
    public string NewPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.Equals(NewPassword, CurrentPassword, StringComparison.Ordinal))
        {
            yield return new ValidationResult(
                "New password must be different from the current password.",
                [nameof(NewPassword)]);
        }
    }
}
