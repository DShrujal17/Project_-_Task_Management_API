using ProjectTaskManagement.Core.Models;
using TaskEntity = ProjectTaskManagement.Core.Entities.Task;

namespace ProjectTaskManagement.Core.Interfaces;

public interface ITaskRepository
{
    Task<TaskEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskEntity?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskEntity>> QueryAsync(TaskFilterCriteria criteria, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskEntity>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskEntity>> GetByAssigneeIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskEntity>> GetByManagerIdAsync(int managerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(TaskEntity task, CancellationToken cancellationToken = default);
    void Update(TaskEntity task);
    void Remove(TaskEntity task);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
