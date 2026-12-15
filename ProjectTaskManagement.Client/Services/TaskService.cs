using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public interface ITaskService
{
    Task<ApiResult<IReadOnlyList<TaskModel>>> GetTasksAsync(TaskFilterModel? filter = null, CancellationToken cancellationToken = default);
}

public class TaskService : ITaskService
{
    private readonly ApiClient _apiClient;

    public TaskService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<IReadOnlyList<TaskModel>>> GetTasksAsync(
        TaskFilterModel? filter = null,
        CancellationToken cancellationToken = default)
    {
        var uri = BuildQueryUri("api/tasks", filter);
        return _apiClient.GetAsync<IReadOnlyList<TaskModel>>(uri, cancellationToken);
    }

    private static string BuildQueryUri(string basePath, TaskFilterModel? filter)
    {
        if (filter is null)
        {
            return basePath;
        }

        var parts = new List<string>();

        if (filter.ProjectId is > 0)
        {
            parts.Add($"projectId={filter.ProjectId.Value}");
        }

        if (filter.Status.HasValue)
        {
            parts.Add($"status={(int)filter.Status.Value}");
        }

        if (filter.Priority.HasValue)
        {
            parts.Add($"priority={(int)filter.Priority.Value}");
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            parts.Add($"search={Uri.EscapeDataString(filter.Search.Trim())}");
        }

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            parts.Add($"sortBy={Uri.EscapeDataString(filter.SortBy.Trim())}");
        }

        if (!string.IsNullOrWhiteSpace(filter.SortOrder))
        {
            parts.Add($"sortOrder={Uri.EscapeDataString(filter.SortOrder.Trim())}");
        }

        return parts.Count == 0 ? basePath : $"{basePath}?{string.Join("&", parts)}";
    }
}
