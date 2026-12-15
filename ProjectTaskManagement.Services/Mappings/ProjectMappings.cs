using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Services.DTOs.Projects;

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
}
