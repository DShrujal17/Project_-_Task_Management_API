using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Projects;
using ProjectTaskManagement.Services.Interfaces;
using ProjectTaskManagement.Services.Mappings;

namespace ProjectTaskManagement.Services.Implementations;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;

    public ProjectService(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        INotificationService notificationService)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    public async Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var projects = currentUserRole == UserRole.Admin
            ? await _projectRepository.GetAllAsync(cancellationToken)
            : await _projectRepository.GetByUserIdAsync(currentUserId, cancellationToken);

        return projects.Select(p => p.ToDto()).ToList();
    }

    public async Task<ServiceResult<ProjectDto>> GetProjectByIdAsync(
        int projectId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<ProjectDto>.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        if (!CanViewProject(project, currentUserId, currentUserRole))
        {
            return ServiceResult<ProjectDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to access this project.");
        }

        return ServiceResult<ProjectDto>.Success(project.ToDto());
    }

    public async Task<ServiceResult<ProjectDto>> CreateProjectAsync(
        int currentUserId,
        UserRole currentUserRole,
        CreateProjectRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (currentUserRole != UserRole.Admin && currentUserRole != UserRole.Manager)
        {
            return ServiceResult<ProjectDto>.Fail(ServiceErrorType.Forbidden, "Only Admin or Manager can create projects.");
        }

        if (request.EndDate.HasValue && request.EndDate.Value < request.StartDate)
        {
            return ServiceResult<ProjectDto>.Fail(ServiceErrorType.Validation, "End date must not precede start date.");
        }

        var creator = await _userRepository.GetByIdAsync(currentUserId, cancellationToken);
        if (creator is null || !creator.IsActive)
        {
            return ServiceResult<ProjectDto>.Fail(ServiceErrorType.Forbidden, "User account is inactive.");
        }

        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = "Active",
            CreatedById = currentUserId
        };

        await _projectRepository.AddAsync(project, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        project.CreatedBy = creator;
        return ServiceResult<ProjectDto>.Success(project.ToDto());
    }

    public async Task<ServiceResult<ProjectDto>> UpdateProjectAsync(
        int projectId,
        int currentUserId,
        UserRole currentUserRole,
        UpdateProjectRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.EndDate.HasValue && request.EndDate.Value < request.StartDate)
        {
            return ServiceResult<ProjectDto>.Fail(ServiceErrorType.Validation, "End date must not precede start date.");
        }

        var project = await _projectRepository.GetByIdForUpdateAsync(projectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<ProjectDto>.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        if (!CanManageProject(project, currentUserId, currentUserRole))
        {
            return ServiceResult<ProjectDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to update this project.");
        }

        project.Name = request.Name.Trim();
        project.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        project.Status = request.Status.Trim();

        await _projectRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult<ProjectDto>.Success(project.ToDto());
    }

    public async Task<ServiceResult> DeleteProjectAsync(
        int projectId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdForUpdateAsync(projectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        if (!CanManageProject(project, currentUserId, currentUserRole))
        {
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "You are not authorized to delete this project.");
        }

        _projectRepository.Remove(project);
        await _projectRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult<IReadOnlyList<ProjectMemberDto>>> GetProjectMembersAsync(
        int projectId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        if (projectId <= 0)
        {
            return ServiceResult<IReadOnlyList<ProjectMemberDto>>.Fail(ServiceErrorType.Validation, "Project ID must be greater than zero.");
        }

        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<IReadOnlyList<ProjectMemberDto>>.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        if (!CanViewProject(project, currentUserId, currentUserRole))
        {
            return ServiceResult<IReadOnlyList<ProjectMemberDto>>.Fail(ServiceErrorType.Forbidden, "You are not authorized to view members of this project.");
        }

        var members = await _projectRepository.GetMembersAsync(projectId, cancellationToken);
        return ServiceResult<IReadOnlyList<ProjectMemberDto>>.Success(members.Select(m => m.ToDto()).ToList());
    }

    public async Task<ServiceResult<ProjectMemberDto>> AddProjectMemberAsync(
        int projectId,
        int currentUserId,
        UserRole currentUserRole,
        AddProjectMemberRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (projectId <= 0)
        {
            return ServiceResult<ProjectMemberDto>.Fail(ServiceErrorType.Validation, "Project ID must be greater than zero.");
        }

        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<ProjectMemberDto>.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        if (!CanManageProject(project, currentUserId, currentUserRole))
        {
            return ServiceResult<ProjectMemberDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to manage members of this project.");
        }

        var targetUser = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (targetUser is null)
        {
            return ServiceResult<ProjectMemberDto>.Fail(ServiceErrorType.NotFound, "User not found.");
        }

        if (!targetUser.IsActive)
        {
            return ServiceResult<ProjectMemberDto>.Fail(ServiceErrorType.Validation, "Inactive users cannot be added to a project.");
        }

        if (await _projectRepository.IsMemberAsync(projectId, request.UserId, cancellationToken))
        {
            return ServiceResult<ProjectMemberDto>.Fail(ServiceErrorType.Conflict, "User is already a member of this project.");
        }

        var member = new ProjectMember
        {
            ProjectId = projectId,
            UserId = request.UserId,
            JoinedAt = DateTime.UtcNow
        };

        await _projectRepository.AddMemberAsync(member, cancellationToken);
        await _projectRepository.SaveChangesAsync(cancellationToken);

        await _notificationService.NotifyProjectMemberAddedAsync(project, request.UserId, currentUserId, cancellationToken);

        member.User = targetUser;
        return ServiceResult<ProjectMemberDto>.Success(member.ToDto());
    }

    public async Task<ServiceResult> RemoveProjectMemberAsync(
        int projectId,
        int memberUserId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        if (projectId <= 0)
        {
            return ServiceResult.Fail(ServiceErrorType.Validation, "Project ID must be greater than zero.");
        }

        if (memberUserId <= 0)
        {
            return ServiceResult.Fail(ServiceErrorType.Validation, "User ID must be greater than zero.");
        }

        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        if (!CanManageProject(project, currentUserId, currentUserRole))
        {
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "You are not authorized to manage members of this project.");
        }

        var member = await _projectRepository.GetMemberAsync(projectId, memberUserId, cancellationToken);
        if (member is null)
        {
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Project member not found.");
        }

        _projectRepository.RemoveMember(member);
        await _projectRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<IReadOnlyList<ProjectProgressDto>> GetProjectsProgressAsync(
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var projects = currentUserRole == UserRole.Admin
            ? await _projectRepository.GetAllWithTasksAsync(cancellationToken)
            : await _projectRepository.GetByUserIdWithTasksAsync(currentUserId, cancellationToken);

        return projects.Select(p => p.ToProgressDto()).ToList();
    }

    public async Task<ServiceResult<ProjectProgressDto>> GetProjectProgressByIdAsync(
        int projectId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        if (projectId <= 0)
        {
            return ServiceResult<ProjectProgressDto>.Fail(ServiceErrorType.Validation, "Project ID must be greater than zero.");
        }

        var project = await _projectRepository.GetByIdWithTasksAsync(projectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<ProjectProgressDto>.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        if (!CanViewProject(project, currentUserId, currentUserRole))
        {
            return ServiceResult<ProjectProgressDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to view progress for this project.");
        }

        return ServiceResult<ProjectProgressDto>.Success(project.ToProgressDto());
    }

    private static bool CanViewProject(Project project, int currentUserId, UserRole currentUserRole)
    {
        return CanManageProject(project, currentUserId, currentUserRole)
            || project.Members.Any(m => m.UserId == currentUserId);
    }

    private static bool CanManageProject(Project project, int currentUserId, UserRole currentUserRole)
    {
        return currentUserRole == UserRole.Admin
            || (currentUserRole == UserRole.Manager && project.CreatedById == currentUserId);
    }
}
