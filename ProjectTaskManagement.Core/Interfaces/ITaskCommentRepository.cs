using ProjectTaskManagement.Core.Entities;
using Task = System.Threading.Tasks.Task;

namespace ProjectTaskManagement.Core.Interfaces;

public interface ITaskCommentRepository
{
    Task<IReadOnlyList<TaskComment>> GetByTaskIdAsync(int taskId, CancellationToken cancellationToken = default);
    Task<TaskComment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(TaskComment comment, CancellationToken cancellationToken = default);
    void Remove(TaskComment comment);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
