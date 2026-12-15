using System.ComponentModel.DataAnnotations;
using ProjectTaskManagement.Core.Enums;
using TaskStatusEnum = ProjectTaskManagement.Core.Enums.TaskStatus;

namespace ProjectTaskManagement.Services.DTOs.Tasks;

public class UpdateTaskRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int? AssignedToId { get; set; }

    [Required]
    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority Priority { get; set; }

    [Required]
    [EnumDataType(typeof(TaskStatusEnum))]
    public TaskStatusEnum Status { get; set; }

    public DateTime? DueDate { get; set; }
}
