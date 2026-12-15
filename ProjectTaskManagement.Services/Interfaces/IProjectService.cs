using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Projects;

namespace ProjectTaskManagement.Services.Interfaces;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProjectDto>> GetProjectByIdAsync(int projectId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProjectDto>> CreateProjectAsync(int currentUserId, UserRole currentUserRole, CreateProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProjectDto>> UpdateProjectAsync(int projectId, int currentUserId, UserRole currentUserRole, UpdateProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteProjectAsync(int projectId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<ProjectMemberDto>>> GetProjectMembersAsync(int projectId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProjectMemberDto>> AddProjectMemberAsync(int projectId, int currentUserId, UserRole currentUserRole, AddProjectMemberRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult> RemoveProjectMemberAsync(int projectId, int memberUserId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectProgressDto>> GetProjectsProgressAsync(int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProjectProgressDto>> GetProjectProgressByIdAsync(int projectId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
}
