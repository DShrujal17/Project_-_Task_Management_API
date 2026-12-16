using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ProjectTaskManagement.Client.Models;

public partial class CreateUserModel : IValidatableObject
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(256, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 256 characters.")]
    public string Email { get; set; } = string.Empty;

    [StringLength(128, MinimumLength = 8, ErrorMessage = "Temporary password must be between 8 and 128 characters.")]
    public string? TemporaryPassword { get; set; }

    [Required(ErrorMessage = "Role is required.")]
    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; set; } = UserRole.Employee;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Role != UserRole.Manager && Role != UserRole.Employee)
        {
            yield return new ValidationResult(
                "Only Manager and Employee accounts can be created.",
                [nameof(Role)]);
        }

        if (!string.IsNullOrWhiteSpace(TemporaryPassword) &&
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

public class CreateUserResultModel
{
    public UserProfileModel User { get; set; } = new();
    public string TemporaryPassword { get; set; } = string.Empty;
}

public class UpdateUserModel
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(256, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 256 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required.")]
    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; set; } = UserRole.Employee;

    public bool IsActive { get; set; } = true;
}

public class DeactivateUserOptionsModel
{
    public int? ReassignProjectsToUserId { get; set; }
    public bool RemoveOwnedProjects { get; set; }
    public int? ReassignTasksToUserId { get; set; }
    public bool UnassignTasks { get; set; }
    public bool DeleteAssignedTasks { get; set; }
}
