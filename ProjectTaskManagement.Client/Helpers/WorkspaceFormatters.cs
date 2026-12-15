using System.Security.Claims;
using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Helpers;

public static class WorkspaceFormatters
{
    public static string GetRoleBadgeClass(UserRole role) => role switch
    {
        UserRole.Admin => "badge-tomato",
        UserRole.Manager => "badge-forest",
        _ => "badge-oat"
    };

    public static string GetProjectStatusBadgeClass(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return "badge-oat";
        }

        return status.Trim().ToLowerInvariant() switch
        {
            "completed" => "badge-forest",
            "active" or "inprogress" or "in progress" => "badge-forest-soft",
            "on hold" or "onhold" or "delayed" or "cancelled" => "badge-tomato",
            _ => "badge-oat"
        };
    }

    public static string GetTaskStatusLabel(TaskItemStatus status) => status switch
    {
        TaskItemStatus.ToDo => "To Do",
        TaskItemStatus.InProgress => "In Progress",
        TaskItemStatus.InReview => "In Review",
        TaskItemStatus.Completed => "Completed",
        _ => status.ToString()
    };

    public static string GetTaskStatusBadgeClass(TaskItemStatus status) => status switch
    {
        TaskItemStatus.Completed => "badge-forest",
        TaskItemStatus.InReview => "badge-tomato-soft",
        TaskItemStatus.InProgress => "badge-forest-soft",
        _ => "badge-oat"
    };

    public static string GetPriorityBadgeClass(TaskPriority priority) => priority switch
    {
        TaskPriority.Critical => "badge-tomato",
        TaskPriority.High => "badge-tomato-soft",
        TaskPriority.Medium => "badge-forest-soft",
        _ => "badge-oat"
    };

    public static bool IsOverdue(TaskModel task) =>
        task.DueDate.HasValue &&
        task.Status != TaskItemStatus.Completed &&
        task.DueDate.Value.Date < DateTime.UtcNow.Date;

    public static IReadOnlyList<TaskItemStatus> GetAllowedEmployeeStatuses(TaskItemStatus current) => current switch
    {
        TaskItemStatus.ToDo => [TaskItemStatus.ToDo, TaskItemStatus.InProgress],
        TaskItemStatus.InProgress => [TaskItemStatus.ToDo, TaskItemStatus.InProgress, TaskItemStatus.InReview],
        TaskItemStatus.InReview => [TaskItemStatus.InProgress, TaskItemStatus.InReview],
        TaskItemStatus.Completed => [TaskItemStatus.Completed],
        _ => [current]
    };

    public static IReadOnlyList<TaskItemStatus> GetAllowedStatusesForUser(
        bool isManager,
        bool isAdmin,
        TaskItemStatus current)
    {
        if (isManager)
        {
            return Enum.GetValues<TaskItemStatus>();
        }

        if (isAdmin)
        {
            return current == TaskItemStatus.Completed
                ? [TaskItemStatus.Completed]
                : [TaskItemStatus.ToDo, TaskItemStatus.InProgress, TaskItemStatus.InReview];
        }

        return GetAllowedEmployeeStatuses(current);
    }

    public static string GetDashboardRoute(ClaimsPrincipal user)
    {
        if (user.IsInRole(nameof(UserRole.Admin)))
        {
            return "admin/dashboard";
        }

        if (user.IsInRole(nameof(UserRole.Manager)))
        {
            return "manager/dashboard";
        }

        if (user.IsInRole(nameof(UserRole.Employee)))
        {
            return "employee/dashboard";
        }

        return "";
    }

    public static string GetInitials(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return "U";
        }

        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 1)
        {
            return char.ToUpperInvariant(parts[0][0]).ToString();
        }

        return $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}";
    }
}
