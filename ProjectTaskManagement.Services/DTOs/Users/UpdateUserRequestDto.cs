using System.ComponentModel.DataAnnotations;
using ProjectTaskManagement.Core.Enums;

namespace ProjectTaskManagement.Services.DTOs.Users;

public class UpdateUserRequestDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256, MinimumLength = 5)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; set; }

    public bool IsActive { get; set; }
}
