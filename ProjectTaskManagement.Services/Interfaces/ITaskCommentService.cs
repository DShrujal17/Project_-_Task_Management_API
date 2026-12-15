using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Services.Common;
using ProjectTaskManagement.Services.DTOs.Comments;

namespace ProjectTaskManagement.Services.Interfaces;

public interface ITaskCommentService
{
    Task<ServiceResult<IReadOnlyList<TaskCommentDto>>> GetCommentsByTaskIdAsync(int taskId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<ServiceResult<TaskCommentDto>> AddCommentAsync(int taskId, int currentUserId, UserRole currentUserRole, CreateTaskCommentRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteCommentAsync(int taskId, int commentId, int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
}
