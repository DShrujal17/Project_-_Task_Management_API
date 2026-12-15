using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public interface IDashboardService
{
    Task<ApiResult<DashboardSummaryModel>> GetSummaryAsync(CancellationToken cancellationToken = default);
}

public class DashboardService : IDashboardService
{
    private readonly ApiClient _apiClient;

    public DashboardService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<DashboardSummaryModel>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<DashboardSummaryModel>("api/dashboard/summary", cancellationToken);
    }
}
