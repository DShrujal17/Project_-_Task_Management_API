using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Core.Models;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Tasks;
using ProjectTaskManagement.Services.Interfaces;
using ProjectTaskManagement.Services.Mappings;
using TaskEntity = ProjectTaskManagement.Core.Entities.Task;
using TaskStatusEnum = ProjectTaskManagement.Core.Enums.TaskStatus;

namespace ProjectTaskManagement.Services.Implementations;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;

    public TaskService(
        ITaskRepository taskRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        INotificationService notificationService)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    public async Task<ServiceResult<IReadOnlyList<TaskDto>>> GetTasksAsync(
        int currentUserId,
        UserRole currentUserRole,
        TaskQueryDto? query = null,
        CancellationToken cancellationToken = default)
    {
        if (query?.ProjectId is int projectId)
        {
            return await GetTasksByProjectAsync(projectId, currentUserId, currentUserRole, query, cancellationToken);
        }

        var criteria = BuildCriteria(currentUserId, currentUserRole, onlyAssigned: false, projectId: null, query);
        var tasks = await _taskRepository.QueryAsync(criteria, cancellationToken);

        return ServiceResult<IReadOnlyList<TaskDto>>.Success(tasks.Select(t => t.ToDto()).ToList());
    }

    public async Task<ServiceResult<IReadOnlyList<TaskDto>>> GetTasksByProjectAsync(
        int projectId,
        int currentUserId,
        UserRole currentUserRole,
        TaskQueryDto? query = null,
        CancellationToken cancellationToken = default)
    {
        if (projectId <= 0)
        {
            return ServiceResult<IReadOnlyList<TaskDto>>.Fail(ServiceErrorType.Validation, "Project ID must be greater than zero.");
        }

        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<IReadOnlyList<TaskDto>>.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        var isManagerOrAdminOwner = CanManageProject(project, currentUserId, currentUserRole);
        var isMember = project.Members.Any(m => m.UserId == currentUserId);

        if (!isManagerOrAdminOwner && !isMember)
        {
            return ServiceResult<IReadOnlyList<TaskDto>>.Fail(ServiceErrorType.Forbidden, "You are not authorized to access tasks in this project.");
        }

        var criteria = BuildCriteria(
            currentUserId,
            currentUserRole,
            onlyAssigned: !isManagerOrAdminOwner,
            projectId: projectId,
            query);

        var tasks = await _taskRepository.QueryAsync(criteria, cancellationToken);
        return ServiceResult<IReadOnlyList<TaskDto>>.Success(tasks.Select(t => t.ToDto()).ToList());
    }

    public async Task<IReadOnlyList<TaskDto>> GetMyTasksAsync(
        int currentUserId,
        TaskQueryDto? query = null,
        CancellationToken cancellationToken = default)
    {
        var criteria = BuildCriteria(
            currentUserId,
            UserRole.Employee,
            onlyAssigned: true,
            projectId: query?.ProjectId,
            query);

        var tasks = await _taskRepository.QueryAsync(criteria, cancellationToken);
        return tasks.Select(t => t.ToDto()).ToList();
    }

    public async Task<ServiceResult<TaskDto>> GetTaskByIdAsync(
        int taskId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        if (taskId <= 0)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Validation, "Task ID must be greater than zero.");
        }

        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);
        if (task is null)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.NotFound, "Task not found.");
        }

        if (!await CanViewTaskAsync(task, currentUserId, currentUserRole, cancellationToken))
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to access this task.");
        }

        return ServiceResult<TaskDto>.Success(task.ToDto());
    }

    public async Task<ServiceResult<TaskDto>> CreateTaskAsync(
        int currentUserId,
        UserRole currentUserRole,
        CreateTaskRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (currentUserRole != UserRole.Admin && currentUserRole != UserRole.Manager)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Forbidden, "Only Admin or Manager can create tasks.");
        }

        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.NotFound, "Project not found.");
        }

        if (!CanManageProject(project, currentUserId, currentUserRole))
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to create tasks in this project.");
        }

        var creator = await _userRepository.GetByIdAsync(currentUserId, cancellationToken);
        if (creator is null || !creator.IsActive)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Forbidden, "User account is inactive.");
        }

        var assigneeResult = await ValidateAssigneeAsync(request.ProjectId, request.AssignedToId, cancellationToken);
        if (!assigneeResult.IsSuccess)
        {
            return ServiceResult<TaskDto>.Fail(assigneeResult.ErrorType, assigneeResult.ErrorMessage!);
        }

        var task = new TaskEntity
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            ProjectId = request.ProjectId,
            AssignedToId = request.AssignedToId,
            CreatedById = currentUserId,
            Priority = request.Priority,
            Status = TaskStatusEnum.ToDo,
            DueDate = request.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        await _taskRepository.AddAsync(task, cancellationToken);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        await _notificationService.NotifyTaskAssignedAsync(task, currentUserId, project.Name, cancellationToken);

        task.Project = project;
        task.CreatedBy = creator;
        task.AssignedTo = assigneeResult.Data;

        return ServiceResult<TaskDto>.Success(task.ToDto());
    }

    public async Task<ServiceResult<TaskDto>> UpdateTaskAsync(
        int taskId,
        int currentUserId,
        UserRole currentUserRole,
        UpdateTaskRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (taskId <= 0)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Validation, "Task ID must be greater than zero.");
        }

        if (currentUserRole != UserRole.Admin && currentUserRole != UserRole.Manager)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Forbidden, "Only Admin or Manager can update task details.");
        }

        var task = await _taskRepository.GetByIdForUpdateAsync(taskId, cancellationToken);
        if (task is null)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.NotFound, "Task not found.");
        }

        if (!CanManageProject(task.Project, currentUserId, currentUserRole))
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to update this task.");
        }

        var assigneeResult = await ValidateAssigneeAsync(task.ProjectId, request.AssignedToId, cancellationToken);
        if (!assigneeResult.IsSuccess)
        {
            return ServiceResult<TaskDto>.Fail(assigneeResult.ErrorType, assigneeResult.ErrorMessage!);
        }

        var previousAssigneeId = task.AssignedToId;
        var previousPriority = task.Priority;
        var previousStatus = task.Status;

        task.Title = request.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        task.AssignedToId = request.AssignedToId;
        task.Priority = request.Priority;
        task.Status = request.Status;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await _taskRepository.SaveChangesAsync(cancellationToken);

        if (task.AssignedToId.HasValue && task.AssignedToId != previousAssigneeId)
        {
            await _notificationService.NotifyTaskAssignedAsync(task, currentUserId, task.Project?.Name, cancellationToken);
        }

        var changes = new List<string>();
        if (previousStatus != task.Status)
        {
            changes.Add($"Status changed from {previousStatus} to {task.Status}");
        }
        if (previousPriority != task.Priority)
        {
            changes.Add($"Priority changed from {previousPriority} to {task.Priority}");
        }
        if (changes.Count > 0)
        {
            await _notificationService.NotifyTaskStatusOrPriorityChangedAsync(
                task,
                currentUserId,
                string.Join("; ", changes) + ".",
                cancellationToken);
        }

        task.AssignedTo = assigneeResult.Data;

        return ServiceResult<TaskDto>.Success(task.ToDto());
    }

    public async Task<ServiceResult<TaskDto>> UpdateTaskStatusAsync(
        int taskId,
        int currentUserId,
        UserRole currentUserRole,
        UpdateTaskStatusRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (taskId <= 0)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Validation, "Task ID must be greater than zero.");
        }

        var task = await _taskRepository.GetByIdForUpdateAsync(taskId, cancellationToken);
        if (task is null)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.NotFound, "Task not found.");
        }

        var isOwnerOrAdmin = CanManageProject(task.Project, currentUserId, currentUserRole);
        var isAssignedMember = task.AssignedToId == currentUserId &&
                               await _projectRepository.IsMemberAsync(task.ProjectId, currentUserId, cancellationToken);

        if (!isOwnerOrAdmin && !isAssignedMember)
        {
            return ServiceResult<TaskDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to update the status of this task.");
        }

        if (!IsValidStatusTransition(task.Status, request.Status, currentUserRole))
        {
            return ServiceResult<TaskDto>.Fail(
                ServiceErrorType.Validation,
                $"Invalid status transition from {task.Status} to {request.Status}.");
        }

        if (task.Status != request.Status)
        {
            var previousStatus = task.Status;
            task.Status = request.Status;
            task.UpdatedAt = DateTime.UtcNow;
            await _taskRepository.SaveChangesAsync(cancellationToken);

            await _notificationService.NotifyTaskStatusOrPriorityChangedAsync(
                task,
                currentUserId,
                $"Status changed from {previousStatus} to {task.Status}.",
                cancellationToken);
        }

        return ServiceResult<TaskDto>.Success(task.ToDto());
    }

    public async Task<ServiceResult> DeleteTaskAsync(
        int taskId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        if (taskId <= 0)
        {
            return ServiceResult.Fail(ServiceErrorType.Validation, "Task ID must be greater than zero.");
        }

        if (currentUserRole != UserRole.Admin && currentUserRole != UserRole.Manager)
        {
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "Only Admin or Manager can delete tasks.");
        }

        var task = await _taskRepository.GetByIdForUpdateAsync(taskId, cancellationToken);
        if (task is null)
        {
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Task not found.");
        }

        if (!CanManageProject(task.Project, currentUserId, currentUserRole))
        {
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "You are not authorized to delete this task.");
        }

        _taskRepository.Remove(task);
        await _taskRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    private async Task<ServiceResult<User?>> ValidateAssigneeAsync(
        int projectId,
        int? assignedToId,
        CancellationToken cancellationToken)
    {
        if (!assignedToId.HasValue)
        {
            return ServiceResult<User?>.Success(null);
        }

        var assignee = await _userRepository.GetByIdAsync(assignedToId.Value, cancellationToken);
        if (assignee is null)
        {
            return ServiceResult<User?>.Fail(ServiceErrorType.NotFound, "Assigned user not found.");
        }

        if (!assignee.IsActive)
        {
            return ServiceResult<User?>.Fail(ServiceErrorType.Validation, "Cannot assign a task to an inactive user.");
        }

        if (!await _projectRepository.IsMemberAsync(projectId, assignedToId.Value, cancellationToken))
        {
            return ServiceResult<User?>.Fail(ServiceErrorType.Validation, "Assigned user must be a member of the project.");
        }

        return ServiceResult<User?>.Success(assignee);
    }

    private async Task<bool> CanViewTaskAsync(
        TaskEntity task,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken)
    {
        if (CanManageProject(task.Project, currentUserId, currentUserRole))
        {
            return true;
        }

        return task.AssignedToId == currentUserId &&
               await _projectRepository.IsMemberAsync(task.ProjectId, currentUserId, cancellationToken);
    }

    private static bool CanManageProject(Project project, int currentUserId, UserRole currentUserRole)
    {
        return currentUserRole == UserRole.Admin
            || (currentUserRole == UserRole.Manager && project.CreatedById == currentUserId);
    }

    private static bool IsValidStatusTransition(
        TaskStatusEnum currentStatus,
        TaskStatusEnum newStatus,
        UserRole userRole)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        if (userRole == UserRole.Admin || userRole == UserRole.Manager)
        {
            return true;
        }

        return (currentStatus, newStatus) switch
        {
            (TaskStatusEnum.ToDo, TaskStatusEnum.InProgress) => true,
            (TaskStatusEnum.InProgress, TaskStatusEnum.ToDo) => true,
            (TaskStatusEnum.InProgress, TaskStatusEnum.InReview) => true,
            (TaskStatusEnum.InReview, TaskStatusEnum.InProgress) => true,
            (TaskStatusEnum.InReview, TaskStatusEnum.Completed) => true,
            _ => false
        };
    }

    private static TaskFilterCriteria BuildCriteria(
        int currentUserId,
        UserRole currentUserRole,
        bool onlyAssigned,
        int? projectId,
        TaskQueryDto? query)
    {
        var sortBy = ParseSortField(query?.SortBy);
        var sortDescending = ParseSortDescending(sortBy, query?.SortOrder);

        return new TaskFilterCriteria
        {
            CurrentUserId = currentUserId,
            CurrentUserRole = currentUserRole,
            OnlyAssignedToCurrentUser = onlyAssigned,
            ProjectId = projectId,
            Status = query?.Status,
            Priority = query?.Priority,
            DueDate = query?.DueDate,
            DueFrom = query?.DueFrom,
            DueTo = query?.DueTo,
            Search = query?.Search,
            SortBy = sortBy,
            SortDescending = sortDescending
        };
    }

    private static TaskSortField ParseSortField(string? sortBy)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return TaskSortField.Default;
        }

        return sortBy.Trim().ToLowerInvariant() switch
        {
            "duedate" => TaskSortField.DueDate,
            "priority" => TaskSortField.Priority,
            "createddate" or "createdat" => TaskSortField.CreatedDate,
            _ => TaskSortField.Default
        };
    }

    private static bool ParseSortDescending(TaskSortField sortBy, string? sortOrder)
    {
        if (!string.IsNullOrWhiteSpace(sortOrder))
        {
            return string.Equals(sortOrder.Trim(), "desc", StringComparison.OrdinalIgnoreCase);
        }

        return sortBy is TaskSortField.Priority or TaskSortField.CreatedDate or TaskSortField.Default;
    }
}
