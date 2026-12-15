using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Infrastructure.Data;
using TaskEntity = ProjectTaskManagement.Core.Entities.Task;

namespace ProjectTaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TaskEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await QueryWithDetails(asNoTracking: true)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<TaskEntity?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        return await QueryWithDetails(asNoTracking: false)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<TaskEntity>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        return await QueryWithDetails(asNoTracking: true)
            .Where(t => t.ProjectId == projectId)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskEntity>> GetByAssigneeIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await QueryWithDetails(asNoTracking: true)
            .Where(t => t.AssignedToId == userId &&
                        (t.Project.CreatedById == userId || t.Project.Members.Any(m => m.UserId == userId)))
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskEntity>> GetByManagerIdAsync(int managerId, CancellationToken cancellationToken = default)
    {
        return await QueryWithDetails(asNoTracking: true)
            .Where(t => t.Project.CreatedById == managerId ||
                        (t.AssignedToId == managerId && t.Project.Members.Any(m => m.UserId == managerId)))
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await QueryWithDetails(asNoTracking: true)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TaskEntity task, CancellationToken cancellationToken = default)
    {
        await _context.Tasks.AddAsync(task, cancellationToken);
    }

    public void Update(TaskEntity task)
    {
        _context.Tasks.Update(task);
    }

    public void Remove(TaskEntity task)
    {
        _context.Tasks.Remove(task);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<TaskEntity> QueryWithDetails(bool asNoTracking)
    {
        IQueryable<TaskEntity> query = _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .Include(t => t.CreatedBy);

        return asNoTracking ? query.AsNoTracking() : query;
    }
}
