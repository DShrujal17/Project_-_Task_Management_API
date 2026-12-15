using System.ComponentModel.DataAnnotations;
using ProjectTaskManagement.Core.Enums;

namespace ProjectTaskManagement.Services.DTOs.Users;

public class CreateUserRequestDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256, MinimumLength = 5)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Temporary password must be between 8 and 128 characters.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,128}$",
        ErrorMessage = "Temporary password must include uppercase, lowercase, digit, and special character.")]
    public string TemporaryPassword { get; set; } = string.Empty;

    [Required]
    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; set; }
}
