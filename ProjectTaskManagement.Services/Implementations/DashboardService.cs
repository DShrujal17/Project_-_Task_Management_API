using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Services.DTOs.Dashboard;
using ProjectTaskManagement.Services.Interfaces;
using TaskStatusEnum = ProjectTaskManagement.Core.Enums.TaskStatus;

namespace ProjectTaskManagement.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly IProjectRepository _projectRepository;
    private readonly ITaskRepository _taskRepository;

    public DashboardService(
        IProjectRepository projectRepository,
        ITaskRepository taskRepository)
    {
        _projectRepository = projectRepository;
        _taskRepository = taskRepository;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(
        int currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var projects = currentUserRole == UserRole.Admin
            ? await _projectRepository.GetAllAsync(cancellationToken)
            : await _projectRepository.GetByUserIdAsync(currentUserId, cancellationToken);

        var tasks = currentUserRole switch
        {
            UserRole.Admin => await _taskRepository.GetAllAsync(cancellationToken),
            UserRole.Manager => await _taskRepository.GetByManagerIdAsync(currentUserId, cancellationToken),
            _ => await _taskRepository.GetByAssigneeIdAsync(currentUserId, cancellationToken)
        };

        var now = DateTime.UtcNow;
        var totalTasks = tasks.Count;
        var completedTasks = tasks.Count(t => t.Status == TaskStatusEnum.Completed);

        return new DashboardSummaryDto
        {
            TotalProjects = projects.Count,
            TotalTasks = totalTasks,
            CompletedTasks = completedTasks,
            PendingTasks = totalTasks - completedTasks,
            ToDoTasks = tasks.Count(t => t.Status == TaskStatusEnum.ToDo),
            InProgressTasks = tasks.Count(t => t.Status == TaskStatusEnum.InProgress),
            InReviewTasks = tasks.Count(t => t.Status == TaskStatusEnum.InReview),
            OverdueTasks = tasks.Count(t =>
                t.Status != TaskStatusEnum.Completed &&
                t.DueDate.HasValue &&
                t.DueDate.Value < now)
        };
    }
}
