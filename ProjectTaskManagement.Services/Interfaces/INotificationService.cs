using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Notifications;
using TaskEntity = ProjectTaskManagement.Core.Entities.Task;
using Task = System.Threading.Tasks.Task;

namespace ProjectTaskManagement.Services.Interfaces;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetMyNotificationsAsync(
        int userId,
        bool unreadOnly = false,
        int? take = null,
        CancellationToken cancellationToken = default);

    Task<NotificationUnreadCountDto> GetUnreadCountAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<NotificationDto>> MarkAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default);

    Task MarkAllAsReadAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task NotifyTaskAssignedAsync(
        TaskEntity task,
        int actorUserId,
        string? projectName = null,
        CancellationToken cancellationToken = default);

    Task NotifyProjectMemberAddedAsync(
        Project project,
        int addedUserId,
        int actorUserId,
        CancellationToken cancellationToken = default);

    Task NotifyTaskStatusOrPriorityChangedAsync(
        TaskEntity task,
        int actorUserId,
        string changeSummary,
        CancellationToken cancellationToken = default);

    Task NotifyTaskCommentAddedAsync(
        TaskEntity task,
        int actorUserId,
        string authorName,
        CancellationToken cancellationToken = default);

    Task<int> GenerateDueAndOverdueNotificationsAsync(CancellationToken cancellationToken = default);
}
