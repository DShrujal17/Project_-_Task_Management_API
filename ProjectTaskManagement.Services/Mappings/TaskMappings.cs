using ProjectTaskManagement.Services.DTOs.Tasks;
using TaskEntity = ProjectTaskManagement.Core.Entities.Task;

namespace ProjectTaskManagement.Services.Mappings;

public static class TaskMappings
{
    public static TaskDto ToDto(this TaskEntity task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            ProjectId = task.ProjectId,
            ProjectName = task.Project?.Name ?? string.Empty,
            AssignedToId = task.AssignedToId,
            AssignedToName = task.AssignedTo?.FullName,
            CreatedById = task.CreatedById,
            CreatedByName = task.CreatedBy?.FullName ?? string.Empty,
            Priority = task.Priority,
            Status = task.Status,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}

