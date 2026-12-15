using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Services.DTOs.Comments;

namespace ProjectTaskManagement.Services.Interfaces;

public interface ITaskCommentService
{
    Task<IReadOnlyList<TaskCommentDto>> GetCommentsByTaskIdAsync(int taskId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<TaskCommentDto> AddCommentAsync(int taskId, int currentUserId, UserRole currentUserRole, CreateTaskCommentRequestDto request, CancellationToken cancellationToken = default);
}
