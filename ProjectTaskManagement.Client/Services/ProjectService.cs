using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public interface IProjectService
{
    Task<ApiResult<IReadOnlyList<ProjectModel>>> GetProjectsAsync(CancellationToken cancellationToken = default);
    Task<ApiResult<ProjectModel>> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<IReadOnlyList<ProjectProgressModel>>> GetProjectsProgressAsync(CancellationToken cancellationToken = default);
    Task<ApiResult<ProjectProgressModel>> GetProjectProgressByIdAsync(int projectId, CancellationToken cancellationToken = default);
    Task<ApiResult<ProjectModel>> CreateProjectAsync(CreateProjectModel request, CancellationToken cancellationToken = default);
    Task<ApiResult<ProjectModel>> UpdateProjectAsync(int id, UpdateProjectModel request, CancellationToken cancellationToken = default);
    Task<ApiResult> DeleteProjectAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<IReadOnlyList<ProjectMemberModel>>> GetProjectMembersAsync(int projectId, CancellationToken cancellationToken = default);
    Task<ApiResult<ProjectMemberModel>> AddProjectMemberAsync(int projectId, int userId, CancellationToken cancellationToken = default);
    Task<ApiResult> RemoveProjectMemberAsync(int projectId, int userId, CancellationToken cancellationToken = default);
}

public class ProjectService : IProjectService
{
    private readonly ApiClient _apiClient;

    public ProjectService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<IReadOnlyList<ProjectModel>>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<IReadOnlyList<ProjectModel>>("api/projects", cancellationToken);
    }

    public Task<ApiResult<ProjectModel>> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<ProjectModel>($"api/projects/{id}", cancellationToken);
    }

    public Task<ApiResult<IReadOnlyList<ProjectProgressModel>>> GetProjectsProgressAsync(CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<IReadOnlyList<ProjectProgressModel>>("api/projects/progress", cancellationToken);
    }

    public Task<ApiResult<ProjectProgressModel>> GetProjectProgressByIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<ProjectProgressModel>($"api/projects/{projectId}/progress", cancellationToken);
    }

    public Task<ApiResult<ProjectModel>> CreateProjectAsync(
        CreateProjectModel request,
        CancellationToken cancellationToken = default)
    {
        var payload = new CreateProjectModel
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        return _apiClient.PostAsync<CreateProjectModel, ProjectModel>("api/projects", payload, cancellationToken);
    }

    public Task<ApiResult<ProjectModel>> UpdateProjectAsync(
        int id,
        UpdateProjectModel request,
        CancellationToken cancellationToken = default)
    {
        var payload = new UpdateProjectModel
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = request.Status.Trim()
        };

        return _apiClient.PutAsync<UpdateProjectModel, ProjectModel>($"api/projects/{id}", payload, cancellationToken);
    }

    public Task<ApiResult> DeleteProjectAsync(int id, CancellationToken cancellationToken = default)
    {
        return _apiClient.DeleteAsync($"api/projects/{id}", cancellationToken);
    }

    public Task<ApiResult<IReadOnlyList<ProjectMemberModel>>> GetProjectMembersAsync(
        int projectId,
        CancellationToken cancellationToken = default)
    {
        return _apiClient.GetAsync<IReadOnlyList<ProjectMemberModel>>($"api/projects/{projectId}/members", cancellationToken);
    }

    public Task<ApiResult<ProjectMemberModel>> AddProjectMemberAsync(
        int projectId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return _apiClient.PostAsync<AddProjectMemberModel, ProjectMemberModel>(
            $"api/projects/{projectId}/members",
            new AddProjectMemberModel { UserId = userId },
            cancellationToken);
    }

    public Task<ApiResult> RemoveProjectMemberAsync(
        int projectId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        return _apiClient.DeleteAsync($"api/projects/{projectId}/members/{userId}", cancellationToken);
    }
}
