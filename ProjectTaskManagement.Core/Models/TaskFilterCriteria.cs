using ProjectTaskManagement.Core.Enums;
using TaskStatusEnum = ProjectTaskManagement.Core.Enums.TaskStatus;

namespace ProjectTaskManagement.Core.Models;

public enum TaskSortField
{
    Default = 0,
    DueDate = 1,
    Priority = 2,
    CreatedDate = 3
}

public class TaskFilterCriteria
{
    public int CurrentUserId { get; set; }
    public UserRole CurrentUserRole { get; set; }
    public bool OnlyAssignedToCurrentUser { get; set; }
    public int? ProjectId { get; set; }
    public TaskStatusEnum? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? DueFrom { get; set; }
    public DateTime? DueTo { get; set; }
    public string? Search { get; set; }
    public TaskSortField SortBy { get; set; } = TaskSortField.Default;
    public bool SortDescending { get; set; }
}
