using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Services.DTOs.Projects;

namespace ProjectTaskManagement.Services.Interfaces;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ProjectDto?> GetProjectByIdAsync(int projectId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ProjectDto> CreateProjectAsync(int currentUserId, CreateProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<ProjectDto?> UpdateProjectAsync(int projectId, int currentUserId, UserRole currentUserRole, UpdateProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteProjectAsync(int projectId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectMemberDto>> GetProjectMembersAsync(int projectId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ProjectMemberDto> AddProjectMemberAsync(int projectId, int currentUserId, UserRole currentUserRole, AddProjectMemberRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> RemoveProjectMemberAsync(int projectId, int memberUserId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
}
