using ProjectTaskManagement.Core.Entities;
using Task = System.Threading.Tasks.Task;

namespace ProjectTaskManagement.Core.Interfaces;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Project?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<Project?> GetByIdWithMembersAsync(int id, CancellationToken cancellationToken = default);
    Task<Project?> GetByIdWithTasksAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> GetAllWithTasksAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> GetByUserIdWithTasksAsync(int userId, CancellationToken cancellationToken = default);
    Task<bool> IsMemberAsync(int projectId, int userId, CancellationToken cancellationToken = default);
    Task<ProjectMember?> GetMemberAsync(int projectId, int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectMember>> GetMembersAsync(int projectId, CancellationToken cancellationToken = default);
    Task AddAsync(Project project, CancellationToken cancellationToken = default);
    Task AddMemberAsync(ProjectMember member, CancellationToken cancellationToken = default);
    void Update(Project project);
    void Remove(Project project);
    void RemoveMember(ProjectMember member);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
