using System.ComponentModel.DataAnnotations;
using TaskStatusEnum = ProjectTaskManagement.Core.Enums.TaskStatus;

namespace ProjectTaskManagement.Services.DTOs.Tasks;

public class UpdateTaskStatusRequestDto
{
    [Required]
    [EnumDataType(typeof(TaskStatusEnum))]
    public TaskStatusEnum Status { get; set; }
}
