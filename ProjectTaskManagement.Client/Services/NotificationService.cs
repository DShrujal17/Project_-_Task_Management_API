using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public interface INotificationService
{
    event Action? OnUnreadCountChanged;
    int UnreadCount { get; }

    Task<ApiResult<IReadOnlyList<NotificationModel>>> GetNotificationsAsync(
        bool unreadOnly = false,
        int? take = null,
        CancellationToken cancellationToken = default);

    Task<ApiResult<int>> RefreshUnreadCountAsync(CancellationToken cancellationToken = default);

    Task<ApiResult<NotificationModel>> MarkAsReadAsync(int id, CancellationToken cancellationToken = default);

    Task<ApiResult> MarkAllAsReadAsync(CancellationToken cancellationToken = default);
}

public class NotificationService : INotificationService
{
    private readonly ApiClient _apiClient;

    public NotificationService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public event Action? OnUnreadCountChanged;

    public int UnreadCount { get; private set; }

    public Task<ApiResult<IReadOnlyList<NotificationModel>>> GetNotificationsAsync(
        bool unreadOnly = false,
        int? take = null,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (unreadOnly)
        {
            query.Add("unreadOnly=true");
        }

        if (take is > 0)
        {
            query.Add($"take={take.Value}");
        }

        var uri = query.Count == 0
            ? "api/notifications"
            : $"api/notifications?{string.Join("&", query)}";

        return _apiClient.GetAsync<IReadOnlyList<NotificationModel>>(uri, cancellationToken);
    }

    public async Task<ApiResult<int>> RefreshUnreadCountAsync(CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.GetAsync<NotificationUnreadCountModel>("api/notifications/unread-count", cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return ApiResult<int>.Failure(result.StatusCode, result.ErrorMessage ?? "Unable to load unread notification count.");
        }

        UnreadCount = result.Data.UnreadCount;
        OnUnreadCountChanged?.Invoke();
        return ApiResult<int>.Success(UnreadCount, result.StatusCode);
    }

    public async Task<ApiResult<NotificationModel>> MarkAsReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.PatchAsync<object, NotificationModel>($"api/notifications/{id}/read", new { }, cancellationToken);
        if (result.IsSuccess && UnreadCount > 0)
        {
            UnreadCount--;
            OnUnreadCountChanged?.Invoke();
        }

        return result;
    }

    public async Task<ApiResult> MarkAllAsReadAsync(CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.PatchAsync<object, object>("api/notifications/read-all", new { }, cancellationToken);
        if (result.IsSuccess)
        {
            UnreadCount = 0;
            OnUnreadCountChanged?.Invoke();
        }

        return result;
    }
}
