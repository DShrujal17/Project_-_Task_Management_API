using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Comments;
using ProjectTaskManagement.Services.Interfaces;
using ProjectTaskManagement.Services.Mappings;
using TaskEntity = ProjectTaskManagement.Core.Entities.Task;

namespace ProjectTaskManagement.Services.Implementations;

public class TaskCommentService : ITaskCommentService
{
    private readonly ITaskCommentRepository _commentRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;

    public TaskCommentService(
        ITaskCommentRepository commentRepository,
        ITaskRepository taskRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        INotificationService notificationService)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    public async Task<ServiceResult<IReadOnlyList<TaskCommentDto>>> GetCommentsByTaskIdAsync(
        int taskId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var taskAccess = await ValidateTaskAccessAsync(taskId, currentUserId, currentUserRole, cancellationToken);
        if (!taskAccess.IsSuccess)
        {
            return ServiceResult<IReadOnlyList<TaskCommentDto>>.Fail(taskAccess.ErrorType, taskAccess.ErrorMessage!);
        }

        var comments = await _commentRepository.GetByTaskIdAsync(taskId, cancellationToken);
        return ServiceResult<IReadOnlyList<TaskCommentDto>>.Success(comments.Select(c => c.ToDto()).ToList());
    }

    public async Task<ServiceResult<TaskCommentDto>> AddCommentAsync(
        int taskId,
        int currentUserId,
        UserRole currentUserRole,
        CreateTaskCommentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Comment))
        {
            return ServiceResult<TaskCommentDto>.Fail(ServiceErrorType.Validation, "Comment text is required.");
        }

        var taskAccess = await ValidateTaskAccessAsync(taskId, currentUserId, currentUserRole, cancellationToken);
        if (!taskAccess.IsSuccess)
        {
            return ServiceResult<TaskCommentDto>.Fail(taskAccess.ErrorType, taskAccess.ErrorMessage!);
        }

        var author = await _userRepository.GetByIdAsync(currentUserId, cancellationToken);
        if (author is null || !author.IsActive)
        {
            return ServiceResult<TaskCommentDto>.Fail(ServiceErrorType.Forbidden, "User account is inactive.");
        }

        var comment = new TaskComment
        {
            TaskId = taskId,
            UserId = currentUserId,
            Comment = request.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepository.AddAsync(comment, cancellationToken);
        await _commentRepository.SaveChangesAsync(cancellationToken);

        await _notificationService.NotifyTaskCommentAddedAsync(
            taskAccess.Data!,
            currentUserId,
            author.FullName,
            cancellationToken);

        comment.User = author;
        return ServiceResult<TaskCommentDto>.Success(comment.ToDto());
    }

    public async Task<ServiceResult> DeleteCommentAsync(
        int taskId,
        int commentId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        if (commentId <= 0)
        {
            return ServiceResult.Fail(ServiceErrorType.Validation, "Comment ID must be greater than zero.");
        }

        var taskAccess = await ValidateTaskAccessAsync(taskId, currentUserId, currentUserRole, cancellationToken);
        if (!taskAccess.IsSuccess)
        {
            return ServiceResult.Fail(taskAccess.ErrorType, taskAccess.ErrorMessage!);
        }

        var task = taskAccess.Data!;
        var comment = await _commentRepository.GetByIdAsync(commentId, cancellationToken);
        if (comment is null || comment.TaskId != taskId)
        {
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Comment not found.");
        }

        var canDelete = currentUserRole == UserRole.Admin
            || (currentUserRole == UserRole.Manager && task.Project.CreatedById == currentUserId)
            || comment.UserId == currentUserId;

        if (!canDelete)
        {
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "You are not authorized to delete this comment.");
        }

        _commentRepository.Remove(comment);
        await _commentRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    private async Task<ServiceResult<TaskEntity>> ValidateTaskAccessAsync(
        int taskId,
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken)
    {
        if (taskId <= 0)
        {
            return ServiceResult<TaskEntity>.Fail(ServiceErrorType.Validation, "Task ID must be greater than zero.");
        }

        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);
        if (task is null)
        {
            return ServiceResult<TaskEntity>.Fail(ServiceErrorType.NotFound, "Task not found.");
        }

        var hasAccess = currentUserRole == UserRole.Admin
            || (currentUserRole == UserRole.Manager && task.Project.CreatedById == currentUserId)
            || (task.AssignedToId == currentUserId &&
                await _projectRepository.IsMemberAsync(task.ProjectId, currentUserId, cancellationToken));

        if (!hasAccess)
        {
            return ServiceResult<TaskEntity>.Fail(ServiceErrorType.Forbidden, "You are not authorized to access comments on this task.");
        }

        return ServiceResult<TaskEntity>.Success(task);
    }
}
