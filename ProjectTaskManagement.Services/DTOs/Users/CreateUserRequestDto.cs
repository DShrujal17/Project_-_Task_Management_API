using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using ProjectTaskManagement.Core.Enums;

namespace ProjectTaskManagement.Services.DTOs.Users;

public partial class CreateUserRequestDto : IValidatableObject
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256, MinimumLength = 5)]
    public string Email { get; set; } = string.Empty;

    [StringLength(128, MinimumLength = 8, ErrorMessage = "Temporary password must be between 8 and 128 characters.")]
    public string? TemporaryPassword { get; set; }

    [Required]
    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Role == UserRole.Admin)
        {
            yield return new ValidationResult(
                "Only Manager and Employee accounts can be created.",
                [nameof(Role)]);
        }

        if (!string.IsNullOrEmpty(TemporaryPassword) &&
            !PasswordComplexityRegex().IsMatch(TemporaryPassword))
        {
            yield return new ValidationResult(
                "Temporary password must include uppercase, lowercase, digit, and special character.",
                [nameof(TemporaryPassword)]);
        }
    }

    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,128}$")]
    private static partial Regex PasswordComplexityRegex();
}
