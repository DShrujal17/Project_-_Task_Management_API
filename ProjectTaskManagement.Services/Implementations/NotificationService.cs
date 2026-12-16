using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Notifications;
using ProjectTaskManagement.Services.Interfaces;
using TaskEntity = ProjectTaskManagement.Core.Entities.Task;
using TaskStatusEnum = ProjectTaskManagement.Core.Enums.TaskStatus;
using Task = System.Threading.Tasks.Task;

namespace ProjectTaskManagement.Services.Implementations;

public class NotificationService : INotificationService
{
    private const string TypeTaskAssigned = "TaskAssigned";
    private const string TypeProjectMemberAdded = "ProjectMemberAdded";
    private const string TypeTaskUpdated = "TaskUpdated";
    private const string TypeTaskDueSoon = "TaskDueSoon";
    private const string TypeTaskOverdue = "TaskOverdue";
    private const string TypeTaskComment = "TaskComment";

    private readonly INotificationRepository _notificationRepository;
    private readonly ITaskRepository _taskRepository;

    public NotificationService(
        INotificationRepository notificationRepository,
        ITaskRepository taskRepository)
    {
        _notificationRepository = notificationRepository;
        _taskRepository = taskRepository;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetMyNotificationsAsync(
        int userId,
        bool unreadOnly = false,
        int? take = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _notificationRepository.GetByUserIdAsync(userId, unreadOnly, take, cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<NotificationUnreadCountDto> GetUnreadCountAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var count = await _notificationRepository.GetUnreadCountAsync(userId, cancellationToken);
        return new NotificationUnreadCountDto { UnreadCount = count };
    }

    public async Task<ServiceResult<NotificationDto>> MarkAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (notificationId <= 0)
        {
            return ServiceResult<NotificationDto>.Fail(ServiceErrorType.Validation, "Notification ID must be greater than zero.");
        }

        var notification = await _notificationRepository.GetByIdAsync(notificationId, cancellationToken);
        if (notification is null)
        {
            return ServiceResult<NotificationDto>.Fail(ServiceErrorType.NotFound, "Notification not found.");
        }

        if (notification.UserId != userId)
        {
            return ServiceResult<NotificationDto>.Fail(ServiceErrorType.Forbidden, "You are not authorized to access this notification.");
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await _notificationRepository.SaveChangesAsync(cancellationToken);
        }

        return ServiceResult<NotificationDto>.Success(ToDto(notification));
    }

    public Task MarkAllAsReadAsync(int userId, CancellationToken cancellationToken = default)
    {
        return _notificationRepository.MarkAllAsReadAsync(userId, cancellationToken);
    }

    public async Task NotifyTaskAssignedAsync(
        TaskEntity task,
        int actorUserId,
        string? projectName = null,
        CancellationToken cancellationToken = default)
    {
        if (!task.AssignedToId.HasValue || task.AssignedToId.Value == actorUserId)
        {
            return;
        }

        var resolvedProjectName = !string.IsNullOrWhiteSpace(projectName)
            ? projectName
            : task.Project?.Name ?? "Project";

        var notification = BuildNotification(
            task.AssignedToId.Value,
            "New Task Assigned",
            $"You have been assigned to \"{task.Title}\" in project \"{resolvedProjectName}\".",
            TypeTaskAssigned,
            task.ProjectId,
            task.Id);

        await _notificationRepository.AddAsync(notification, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task NotifyProjectMemberAddedAsync(
        Project project,
        int addedUserId,
        int actorUserId,
        CancellationToken cancellationToken = default)
    {
        if (addedUserId == actorUserId)
        {
            return;
        }

        var notification = BuildNotification(
            addedUserId,
            "Added to Project Team",
            $"You were added to the project \"{project.Name}\".",
            TypeProjectMemberAdded,
            project.Id,
            null);

        await _notificationRepository.AddAsync(notification, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task NotifyTaskStatusOrPriorityChangedAsync(
        TaskEntity task,
        int actorUserId,
        string changeSummary,
        CancellationToken cancellationToken = default)
    {
        var recipients = GetTaskRecipientsExcludingActor(task, actorUserId);
        if (recipients.Count == 0)
        {
            return;
        }

        var notifications = recipients.Select(recipientId => BuildNotification(
            recipientId,
            "Task Updated",
            $"\"{task.Title}\": {changeSummary}",
            TypeTaskUpdated,
            task.ProjectId,
            task.Id)).ToList();

        await _notificationRepository.AddRangeAsync(notifications, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task NotifyTaskCommentAddedAsync(
        TaskEntity task,
        int actorUserId,
        string authorName,
        CancellationToken cancellationToken = default)
    {
        var recipients = GetTaskRecipientsExcludingActor(task, actorUserId);
        if (recipients.Count == 0)
        {
            return;
        }

        var notifications = recipients.Select(recipientId => BuildNotification(
            recipientId,
            "New Task Comment",
            $"{authorName} commented on \"{task.Title}\".",
            TypeTaskComment,
            task.ProjectId,
            task.Id)).ToList();

        await _notificationRepository.AddRangeAsync(notifications, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GenerateDueAndOverdueNotificationsAsync(CancellationToken cancellationToken = default)
    {
        var todayUtc = DateTime.UtcNow.Date;
        var tomorrowUtc = todayUtc.AddDays(1);

        var allTasks = await _taskRepository.GetAllAsync(cancellationToken);

        var openDueTasks = allTasks
            .Where(t => t.Status != TaskStatusEnum.Completed && t.DueDate.HasValue)
            .ToList();

        var createdCount = 0;
        var toAdd = new List<Notification>();

        foreach (var task in openDueTasks)
        {
            var dueDate = task.DueDate!.Value.Date;
            string? type = null;
            string? title = null;
            string? message = null;

            if (dueDate < todayUtc)
            {
                type = TypeTaskOverdue;
                title = "Task Overdue";
                message = $"Task \"{task.Title}\" was due on {dueDate:MMM dd, yyyy} and is overdue.";
            }
            else if (dueDate <= tomorrowUtc)
            {
                type = TypeTaskDueSoon;
                title = "Task Due Soon";
                message = $"Task \"{task.Title}\" is due on {dueDate:MMM dd, yyyy}.";
            }

            if (type is null || title is null || message is null)
            {
                continue;
            }

            var recipients = GetTaskRecipientsExcludingActor(task, actorUserId: 0);
            foreach (var recipientId in recipients)
            {
                var alreadyNotifiedToday = await _notificationRepository.ExistsSinceAsync(
                    recipientId,
                    type,
                    task.Id,
                    todayUtc,
                    cancellationToken);

                if (alreadyNotifiedToday)
                {
                    continue;
                }

                toAdd.Add(BuildNotification(
                    recipientId,
                    title,
                    message,
                    type,
                    task.ProjectId,
                    task.Id));
                createdCount++;
            }
        }

        if (toAdd.Count > 0)
        {
            await _notificationRepository.AddRangeAsync(toAdd, cancellationToken);
            await _notificationRepository.SaveChangesAsync(cancellationToken);
        }

        return createdCount;
    }

    private static List<int> GetTaskRecipientsExcludingActor(TaskEntity task, int actorUserId)
    {
        var recipients = new HashSet<int>();

        if (task.AssignedToId.HasValue && task.AssignedToId.Value != actorUserId)
        {
            recipients.Add(task.AssignedToId.Value);
        }

        if (task.Project is not null && task.Project.CreatedById > 0 && task.Project.CreatedById != actorUserId)
        {
            recipients.Add(task.Project.CreatedById);
        }

        return recipients.ToList();
    }

    private static Notification BuildNotification(
        int userId,
        string title,
        string message,
        string type,
        int? projectId,
        int? taskId)
    {
        return new Notification
        {
            UserId = userId,
            Title = title.Length > 150 ? title[..150] : title,
            Message = message.Length > 500 ? message[..500] : message,
            Type = type,
            ProjectId = projectId,
            TaskId = taskId,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    private static NotificationDto ToDto(Notification n) => new()
    {
        Id = n.Id,
        UserId = n.UserId,
        Title = n.Title,
        Message = n.Message,
        Type = n.Type,
        ProjectId = n.ProjectId,
        TaskId = n.TaskId,
        IsRead = n.IsRead,
        CreatedAt = n.CreatedAt
    };
}
