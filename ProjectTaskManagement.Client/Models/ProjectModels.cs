using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Client.Models;

public class ProjectModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int CreatedById { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public int MemberCount { get; set; }
}

public class ProjectProgressModel
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int InReviewTasks { get; set; }
    public int ToDoTasks { get; set; }
    public double ProgressPercentage { get; set; }
}

public class ProjectMemberModel
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime JoinedAt { get; set; }
}

public class CreateProjectModel : IValidatableObject
{
    [Required(ErrorMessage = "Project name is required.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Project name must be between 2 and 200 characters.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Description must not exceed 2000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    public DateTime? EndDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate.HasValue && EndDate.Value.Date < StartDate.Date)
        {
            yield return new ValidationResult(
                "End date must not precede start date.",
                [nameof(EndDate)]);
        }
    }
}

public class UpdateProjectModel : IValidatableObject
{
    [Required(ErrorMessage = "Project name is required.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Project name must be between 2 and 200 characters.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Description must not exceed 2000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "Project status is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Status must be between 2 and 50 characters.")]
    public string Status { get; set; } = "Active";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate.HasValue && EndDate.Value.Date < StartDate.Date)
        {
            yield return new ValidationResult(
                "End date must not precede start date.",
                [nameof(EndDate)]);
        }
    }
}

public class AddProjectMemberModel
{
    [Required(ErrorMessage = "Please select a user.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid user.")]
    public int UserId { get; set; }
}
