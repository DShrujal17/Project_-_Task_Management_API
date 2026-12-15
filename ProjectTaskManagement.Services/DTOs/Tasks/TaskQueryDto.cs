using System.ComponentModel.DataAnnotations;
using ProjectTaskManagement.Core.Enums;
using TaskStatusEnum = ProjectTaskManagement.Core.Enums.TaskStatus;

namespace ProjectTaskManagement.Services.DTOs.Tasks;

public class TaskQueryDto : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int? ProjectId { get; set; }

    [EnumDataType(typeof(TaskStatusEnum))]
    public TaskStatusEnum? Status { get; set; }

    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; set; }

    public DateTime? DueDate { get; set; }
    public DateTime? DueFrom { get; set; }
    public DateTime? DueTo { get; set; }

    [MaxLength(100)]
    public string? Search { get; set; }

    [MaxLength(30)]
    public string? SortBy { get; set; }

    [MaxLength(10)]
    public string? SortOrder { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DueFrom.HasValue && DueTo.HasValue && DueTo.Value.Date < DueFrom.Value.Date)
        {
            yield return new ValidationResult(
                "DueTo must not precede DueFrom.",
                [nameof(DueTo)]);
        }

        if (!string.IsNullOrWhiteSpace(SortBy))
        {
            var normalizedSort = SortBy.Trim().ToLowerInvariant();
            if (normalizedSort is not ("duedate" or "priority" or "createddate" or "createdat"))
            {
                yield return new ValidationResult(
                    "SortBy must be one of: dueDate, priority, createdDate.",
                    [nameof(SortBy)]);
            }
        }

        if (!string.IsNullOrWhiteSpace(SortOrder))
        {
            var normalizedOrder = SortOrder.Trim().ToLowerInvariant();
            if (normalizedOrder is not ("asc" or "desc"))
            {
                yield return new ValidationResult(
                    "SortOrder must be 'asc' or 'desc'.",
                    [nameof(SortOrder)]);
            }
        }
    }
}
