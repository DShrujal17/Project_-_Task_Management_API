using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public interface ITaskService
{
    Task<ApiResult<IReadOnlyList<TaskModel>>> GetTasksAsync(TaskFilterModel? filter = null, CancellationToken cancellationToken = default);
    Task<ApiResult<IReadOnlyList<TaskModel>>> GetMyTasksAsync(TaskFilterModel? filter = null, CancellationToken cancellationToken = default);
    Task<ApiResult<IReadOnlyList<TaskModel>>> GetTasksByProjectAsync(int projectId, TaskFilterModel? filter = null, CancellationToken cancellationToken = default);
    Task<ApiResult<TaskModel>> GetTaskByIdAsync(int taskId, CancellationToken cancellationToken = default);
    Task<ApiResult<TaskModel>> CreateTaskAsync(CreateTaskModel request, CancellationToken cancellationToken = default);
    Task<ApiResult<TaskModel>> UpdateTaskAsync(int id, UpdateTaskModel request, CancellationToken cancellationToken = default);
    Task<ApiResult<TaskModel>> UpdateTaskStatusAsync(int taskId, TaskItemStatus status, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteTaskAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<IReadOnlyList<TaskCommentModel>>> GetCommentsAsync(int taskId, CancellationToken cancellationToken = default);
    Task<ApiResult<TaskCommentModel>> AddCommentAsync(int taskId, CreateTaskCommentModel request, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteCommentAsync(int taskId, int commentId, CancellationToken cancellationToken = default);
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

    public Task<ApiResult<IReadOnlyList<TaskModel>>> GetMyTasksAsync(
        TaskFilterModel? filter = null,
        CancellationToken cancellationToken = default)
    {
        var uri = BuildQueryUri("api/tasks/my", filter);
        return _apiClient.GetAsync<IReadOnlyList<TaskModel>>(uri, cancellationToken);
    }

    public Task<ApiResult<IReadOnlyList<TaskModel>>> GetTasksByProjectAsync(
        int projectId,
        TaskFilterModel? filter = null,
        CancellationToken cancellationToken = default)
    {
        var uri = BuildQueryUri($"api/tasks/project/{projectId}", filter);
        return _apiClient.GetAsync<IReadOnlyList<TaskModel>>(uri, cancellationToken);
    }

    public Task<ApiResult<TaskModel>> GetTaskByIdAsync(
        int taskId,
        CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<TaskModel>($"api/tasks/{taskId}", cancellationToken);
    }

    public Task<ApiResult<TaskModel>> CreateTaskAsync(
        CreateTaskModel request,
        CancellationToken cancellationToken = default)
    {
        var payload = new CreateTaskModel
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            ProjectId = request.ProjectId,
            AssignedToId = request.AssignedToId is > 0 ? request.AssignedToId : null,
            Priority = request.Priority,
            DueDate = request.DueDate
        };

        return _apiClient.PostAsync<CreateTaskModel, TaskModel>("api/tasks", payload, cancellationToken);
    }

    public Task<ApiResult<TaskModel>> UpdateTaskAsync(
        int id,
        UpdateTaskModel request,
        CancellationToken cancellationToken = default)
    {
        var payload = new UpdateTaskModel
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            AssignedToId = request.AssignedToId is > 0 ? request.AssignedToId : null,
            Priority = request.Priority,
            Status = request.Status,
            DueDate = request.DueDate
        };

        return _apiClient.PutAsync<UpdateTaskModel, TaskModel>($"api/tasks/{id}", payload, cancellationToken);
    }

    public Task<ApiResult<TaskModel>> UpdateTaskStatusAsync(
        int taskId,
        TaskItemStatus status,
        CancellationToken cancellationToken = default)
    {
        return _apiClient.PatchAsync<UpdateTaskStatusModel, TaskModel>(
            $"api/tasks/{taskId}/status",
            new UpdateTaskStatusModel { Status = status },
            cancellationToken);
    }

    public Task<ApiResult> DeleteTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        return _apiClient.DeleteAsync($"api/tasks/{id}", cancellationToken);
    }

    public Task<ApiResult<IReadOnlyList<TaskCommentModel>>> GetCommentsAsync(
        int taskId,
        CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<IReadOnlyList<TaskCommentModel>>($"api/tasks/{taskId}/comments", cancellationToken);
    }

    public Task<ApiResult<TaskCommentModel>> AddCommentAsync(
        int taskId,
        CreateTaskCommentModel request,
        CancellationToken cancellationToken = default)
    {
        var payload = new CreateTaskCommentModel
        {
            Comment = request.Comment.Trim()
        };

        return _apiClient.PostAsync<CreateTaskCommentModel, TaskCommentModel>(
            $"api/tasks/{taskId}/comments",
            payload,
            cancellationToken);
    }

    public Task<ApiResult> DeleteCommentAsync(
        int taskId,
        int commentId,
        CancellationToken cancellationToken = default)
    {
        return _apiClient.DeleteAsync($"api/tasks/{taskId}/comments/{commentId}", cancellationToken);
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
