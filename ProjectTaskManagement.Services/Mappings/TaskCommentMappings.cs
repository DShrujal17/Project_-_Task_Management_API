using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Services.DTOs.Comments;

namespace ProjectTaskManagement.Services.Mappings;

public static class TaskCommentMappings
{
    public static TaskCommentDto ToDto(this TaskComment comment)
    {
        return new TaskCommentDto
        {
            Id = comment.Id,
            TaskId = comment.TaskId,
            UserId = comment.UserId,
            AuthorName = comment.User?.FullName ?? string.Empty,
            Comment = comment.Comment,
            CreatedAt = comment.CreatedAt
        };
    }
}
