using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Services.DTOs.Tasks;

namespace ProjectTaskManagement.Services.Interfaces;

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> GetTasksByProjectAsync(int projectId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskDto>> GetMyTasksAsync(int currentUserId, CancellationToken cancellationToken = default);
    Task<TaskDto?> GetTaskByIdAsync(int taskId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<TaskDto> CreateTaskAsync(int currentUserId, UserRole currentUserRole, CreateTaskRequestDto request, CancellationToken cancellationToken = default);
    Task<TaskDto?> UpdateTaskAsync(int taskId, int currentUserId, UserRole currentUserRole, UpdateTaskRequestDto request, CancellationToken cancellationToken = default);
    Task<TaskDto?> UpdateTaskStatusAsync(int taskId, int currentUserId, UserRole currentUserRole, UpdateTaskStatusRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteTaskAsync(int taskId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
}
