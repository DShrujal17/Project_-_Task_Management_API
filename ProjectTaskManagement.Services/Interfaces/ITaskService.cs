using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Tasks;

namespace ProjectTaskManagement.Services.Interfaces;

public interface ITaskService
{
    Task<ServiceResult<IReadOnlyList<TaskDto>>> GetTasksAsync(int currentUserId, UserRole currentUserRole, TaskQueryDto? query = null, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<TaskDto>>> GetTasksByProjectAsync(int projectId, int currentUserId, UserRole currentUserRole, TaskQueryDto? query = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskDto>> GetMyTasksAsync(int currentUserId, TaskQueryDto? query = null, CancellationToken cancellationToken = default);
    Task<ServiceResult<TaskDto>> GetTaskByIdAsync(int taskId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<TaskDto>> CreateTaskAsync(int currentUserId, UserRole currentUserRole, CreateTaskRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<TaskDto>> UpdateTaskAsync(int taskId, int currentUserId, UserRole currentUserRole, UpdateTaskRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<TaskDto>> UpdateTaskStatusAsync(int taskId, int currentUserId, UserRole currentUserRole, UpdateTaskStatusRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteTaskAsync(int taskId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
}
