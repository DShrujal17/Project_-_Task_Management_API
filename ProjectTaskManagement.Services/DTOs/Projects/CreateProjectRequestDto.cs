using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Services.DTOs.Projects;

public class CreateProjectRequestDto : IValidatableObject
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate.HasValue && EndDate.Value < StartDate)
        {
            yield return new ValidationResult(
                "End date must not precede start date.",
                [nameof(EndDate)]);
        }
    }
}
