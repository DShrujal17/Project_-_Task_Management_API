using System.Security.Cryptography;
using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Users;
using ProjectTaskManagement.Services.Interfaces;
using ProjectTaskManagement.Services.Mappings;

namespace ProjectTaskManagement.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly IPasswordHasherService _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IProjectRepository projectRepository,
        ITaskRepository taskRepository,
        IPasswordHasherService passwordHasher)
    {
        _userRepository = userRepository;
        _projectRepository = projectRepository;
        _taskRepository = taskRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<IReadOnlyList<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users.Select(u => u.ToDto()).ToList();
    }

    public async Task<ServiceResult<UserDto>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return ServiceResult<UserDto>.Fail(ServiceErrorType.NotFound, "User not found.");
        }

        return ServiceResult<UserDto>.Success(user.ToDto());
    }

    public async Task<ServiceResult<CreateUserResponseDto>> CreateUserAsync(
        CreateUserRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Role != UserRole.Manager && request.Role != UserRole.Employee)
        {
            return ServiceResult<CreateUserResponseDto>.Fail(
                ServiceErrorType.Validation,
                "Only Manager and Employee accounts can be created.");
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await _userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            return ServiceResult<CreateUserResponseDto>.Fail(
                ServiceErrorType.Conflict,
                "A user with this email already exists.");
        }

        var temporaryPassword = string.IsNullOrWhiteSpace(request.TemporaryPassword)
            ? GenerateTemporaryPassword()
            : request.TemporaryPassword;

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            Role = request.Role,
            IsActive = true,
            MustChangePassword = true,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, temporaryPassword);

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult<CreateUserResponseDto>.Success(new CreateUserResponseDto
        {
            User = user.ToDto(),
            TemporaryPassword = temporaryPassword
        });
    }

    public async Task<ServiceResult<UserDto>> UpdateUserAsync(
        int id,
        int currentAdminId,
        UpdateUserRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdForUpdateAsync(id, cancellationToken);
        if (user is null)
        {
            return ServiceResult<UserDto>.Fail(ServiceErrorType.NotFound, "User not found.");
        }

        if (id == currentAdminId && request.Role != user.Role)
        {
            return ServiceResult<UserDto>.Fail(
                ServiceErrorType.Forbidden,
                "You cannot change your own role.");
        }

        if (id == currentAdminId && !request.IsActive)
        {
            return ServiceResult<UserDto>.Fail(
                ServiceErrorType.Validation,
                "You cannot deactivate your own account.");
        }

        if (user.Role == UserRole.Admin &&
            user.IsActive &&
            (request.Role != UserRole.Admin || !request.IsActive))
        {
            var activeAdmins = await _userRepository.CountActiveAdminsAsync(cancellationToken);
            if (activeAdmins <= 1)
            {
                return ServiceResult<UserDto>.Fail(
                    ServiceErrorType.Validation,
                    "Cannot demote or deactivate the last active Admin.");
            }
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (!string.Equals(user.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase) &&
            await _userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            return ServiceResult<UserDto>.Fail(
                ServiceErrorType.Conflict,
                "A user with this email already exists.");
        }

        user.FullName = request.FullName.Trim();
        user.Email = normalizedEmail;
        user.Role = request.Role;
        user.IsActive = request.IsActive;

        await _userRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult<UserDto>.Success(user.ToDto());
    }

    public async Task<ServiceResult> DeactivateUserAsync(
        int id,
        int currentAdminId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdForUpdateAsync(id, cancellationToken);
        if (user is null)
        {
            return ServiceResult.Fail(ServiceErrorType.NotFound, "User not found.");
        }

        if (id == currentAdminId)
        {
            return ServiceResult.Fail(
                ServiceErrorType.Forbidden,
                "You cannot deactivate your own account.");
        }

        if (user.Role == UserRole.Admin && user.IsActive)
        {
            var activeAdmins = await _userRepository.CountActiveAdminsAsync(cancellationToken);
            if (activeAdmins <= 1)
            {
                return ServiceResult.Fail(
                    ServiceErrorType.Validation,
                    "Cannot deactivate the last active Admin.");
            }
        }

        if (user.IsActive)
        {
            user.IsActive = false;
            await _userRepository.SaveChangesAsync(cancellationToken);
        }

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeactivateUserWithOptionsAsync(
        int id,
        int currentAdminId,
        DeactivateUserOptionsDto options,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdForUpdateAsync(id, cancellationToken);
        if (user is null)
        {
            return ServiceResult.Fail(ServiceErrorType.NotFound, "User not found.");
        }

        if (id == currentAdminId)
        {
            return ServiceResult.Fail(
                ServiceErrorType.Forbidden,
                "You cannot deactivate your own account.");
        }

        if (user.Role == UserRole.Admin && user.IsActive)
        {
            var activeAdmins = await _userRepository.CountActiveAdminsAsync(cancellationToken);
            if (activeAdmins <= 1)
            {
                return ServiceResult.Fail(
                    ServiceErrorType.Validation,
                    "Cannot deactivate the last active Admin.");
            }
        }

        if (options.ReassignProjectsToUserId.HasValue)
        {
            if (options.ReassignProjectsToUserId.Value == id)
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Cannot reassign projects to the user being deactivated.");
            }

            var targetManager = await _userRepository.GetByIdAsync(options.ReassignProjectsToUserId.Value, cancellationToken);
            if (targetManager is null || !targetManager.IsActive ||
                (targetManager.Role != UserRole.Manager && targetManager.Role != UserRole.Admin))
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Target project owner must be an active Manager or Admin.");
            }

            var allProjects = await _projectRepository.GetAllAsync(cancellationToken);
            foreach (var p in allProjects.Where(p => p.CreatedById == id))
            {
                var tracked = await _projectRepository.GetByIdForUpdateAsync(p.Id, cancellationToken);
                if (tracked is not null)
                {
                    tracked.CreatedById = targetManager.Id;
                }
            }
        }
        else if (options.RemoveOwnedProjects)
        {
            var allProjects = await _projectRepository.GetAllAsync(cancellationToken);
            foreach (var p in allProjects.Where(p => p.CreatedById == id))
            {
                var tracked = await _projectRepository.GetByIdForUpdateAsync(p.Id, cancellationToken);
                if (tracked is not null)
                {
                    _projectRepository.Remove(tracked);
                }
            }
        }

        if (options.ReassignTasksToUserId.HasValue)
        {
            if (options.ReassignTasksToUserId.Value == id)
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Cannot reassign tasks to the user being deactivated.");
            }

            var targetEmployee = await _userRepository.GetByIdAsync(options.ReassignTasksToUserId.Value, cancellationToken);
            if (targetEmployee is null || !targetEmployee.IsActive || targetEmployee.Role != UserRole.Employee)
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Target task assignee must be an active Employee.");
            }

            var assignedTasks = await _taskRepository.GetByAssigneeIdAsync(id, cancellationToken);
            var addedProjectIds = new HashSet<int>();
            foreach (var t in assignedTasks)
            {
                var tracked = await _taskRepository.GetByIdForUpdateAsync(t.Id, cancellationToken);
                if (tracked is not null)
                {
                    tracked.AssignedToId = targetEmployee.Id;
                    tracked.UpdatedAt = DateTime.UtcNow;

                    if (addedProjectIds.Add(tracked.ProjectId) &&
                        !await _projectRepository.IsMemberAsync(tracked.ProjectId, targetEmployee.Id, cancellationToken))
                    {
                        await _projectRepository.AddMemberAsync(new ProjectMember
                        {
                            ProjectId = tracked.ProjectId,
                            UserId = targetEmployee.Id,
                            JoinedAt = DateTime.UtcNow
                        }, cancellationToken);
                    }
                }
            }
        }
        else if (options.DeleteAssignedTasks)
        {
            var assignedTasks = await _taskRepository.GetByAssigneeIdAsync(id, cancellationToken);
            foreach (var t in assignedTasks)
            {
                var tracked = await _taskRepository.GetByIdForUpdateAsync(t.Id, cancellationToken);
                if (tracked is not null)
                {
                    _taskRepository.Remove(tracked);
                }
            }
        }
        else if (options.UnassignTasks)
        {
            var assignedTasks = await _taskRepository.GetByAssigneeIdAsync(id, cancellationToken);
            foreach (var t in assignedTasks)
            {
                var tracked = await _taskRepository.GetByIdForUpdateAsync(t.Id, cancellationToken);
                if (tracked is not null)
                {
                    tracked.AssignedToId = null;
                    tracked.UpdatedAt = DateTime.UtcNow;
                }
            }
        }

        if (user.IsActive)
        {
            user.IsActive = false;
        }

        await _userRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    private static string GenerateTemporaryPassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnopqrstuvwxyz";
        const string digits = "23456789";
        const string special = "!@#$%&*?";
        const string all = upper + lower + digits + special;

        Span<char> chars = stackalloc char[12];
        chars[0] = upper[RandomNumberGenerator.GetInt32(upper.Length)];
        chars[1] = lower[RandomNumberGenerator.GetInt32(lower.Length)];
        chars[2] = digits[RandomNumberGenerator.GetInt32(digits.Length)];
        chars[3] = special[RandomNumberGenerator.GetInt32(special.Length)];

        for (var i = 4; i < chars.Length; i++)
        {
            chars[i] = all[RandomNumberGenerator.GetInt32(all.Length)];
        }

        RandomNumberGenerator.Shuffle(chars);
        return new string(chars);
    }
}
