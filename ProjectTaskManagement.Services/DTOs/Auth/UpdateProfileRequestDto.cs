using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Services.DTOs.Auth;

public class UpdateProfileRequestDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256, MinimumLength = 5)]
    public string Email { get; set; } = string.Empty;
}
