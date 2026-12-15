using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Services.DTOs.Projects;
using TaskStatusEnum = ProjectTaskManagement.Core.Enums.TaskStatus;

namespace ProjectTaskManagement.Services.Mappings;

public static class ProjectMappings
{
    public static ProjectDto ToDto(this Project project)
    {
        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Status = project.Status,
            CreatedById = project.CreatedById,
            CreatedByName = project.CreatedBy?.FullName ?? string.Empty,
            MemberCount = project.Members?.Count ?? 0
        };
    }

    public static ProjectMemberDto ToDto(this ProjectMember member)
    {
        return new ProjectMemberDto
        {
            Id = member.Id,
            ProjectId = member.ProjectId,
            UserId = member.UserId,
            FullName = member.User?.FullName ?? string.Empty,
            Email = member.User?.Email ?? string.Empty,
            Role = member.User?.Role ?? default,
            JoinedAt = member.JoinedAt
        };
    }

    public static ProjectProgressDto ToProgressDto(this Project project)
    {
        var tasks = project.Tasks ?? [];
        var totalTasks = tasks.Count;
        var completedTasks = tasks.Count(t => t.Status == TaskStatusEnum.Completed);
        var inProgressTasks = tasks.Count(t => t.Status == TaskStatusEnum.InProgress);
        var inReviewTasks = tasks.Count(t => t.Status == TaskStatusEnum.InReview);
        var toDoTasks = tasks.Count(t => t.Status == TaskStatusEnum.ToDo);

        var progressPercentage = totalTasks == 0
            ? 0
            : Math.Round((double)completedTasks / totalTasks * 100, 2);

        return new ProjectProgressDto
        {
            ProjectId = project.Id,
            ProjectName = project.Name,
            Status = project.Status,
            TotalTasks = totalTasks,
            CompletedTasks = completedTasks,
            InProgressTasks = inProgressTasks,
            InReviewTasks = inReviewTasks,
            ToDoTasks = toDoTasks,
            ProgressPercentage = progressPercentage
        };
    }
}
