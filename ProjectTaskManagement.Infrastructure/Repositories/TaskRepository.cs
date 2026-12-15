using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Core.Models;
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

    public async Task<IReadOnlyList<TaskEntity>> QueryAsync(
        TaskFilterCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var query = QueryWithDetails(asNoTracking: true);

        query = ApplyAccessScope(query, criteria);
        query = ApplyFilters(query, criteria);
        query = ApplySorting(query, criteria.SortBy, criteria.SortDescending);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskEntity>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        return await ApplySorting(
                QueryWithDetails(asNoTracking: true).Where(t => t.ProjectId == projectId),
                TaskSortField.Default,
                sortDescending: true)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskEntity>> GetByAssigneeIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await ApplySorting(
                QueryWithDetails(asNoTracking: true)
                    .Where(t => t.AssignedToId == userId &&
                                (t.Project.CreatedById == userId || t.Project.Members.Any(m => m.UserId == userId))),
                TaskSortField.Default,
                sortDescending: true)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskEntity>> GetByManagerIdAsync(int managerId, CancellationToken cancellationToken = default)
    {
        return await ApplySorting(
                QueryWithDetails(asNoTracking: true)
                    .Where(t => t.Project.CreatedById == managerId ||
                                (t.AssignedToId == managerId && t.Project.Members.Any(m => m.UserId == managerId))),
                TaskSortField.Default,
                sortDescending: true)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TaskEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await ApplySorting(
                QueryWithDetails(asNoTracking: true),
                TaskSortField.Default,
                sortDescending: true)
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

    private static IQueryable<TaskEntity> ApplyAccessScope(
        IQueryable<TaskEntity> query,
        TaskFilterCriteria criteria)
    {
        if (criteria.OnlyAssignedToCurrentUser)
        {
            return query.Where(t => t.AssignedToId == criteria.CurrentUserId &&
                                    (t.Project.CreatedById == criteria.CurrentUserId ||
                                     t.Project.Members.Any(m => m.UserId == criteria.CurrentUserId)));
        }

        return criteria.CurrentUserRole switch
        {
            UserRole.Admin => query,
            UserRole.Manager => query.Where(t =>
                t.Project.CreatedById == criteria.CurrentUserId ||
                (t.AssignedToId == criteria.CurrentUserId &&
                 t.Project.Members.Any(m => m.UserId == criteria.CurrentUserId))),
            _ => query.Where(t =>
                t.AssignedToId == criteria.CurrentUserId &&
                t.Project.Members.Any(m => m.UserId == criteria.CurrentUserId))
        };
    }

    private static IQueryable<TaskEntity> ApplyFilters(
        IQueryable<TaskEntity> query,
        TaskFilterCriteria criteria)
    {
        if (criteria.ProjectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == criteria.ProjectId.Value);
        }

        if (criteria.Status.HasValue)
        {
            query = query.Where(t => t.Status == criteria.Status.Value);
        }

        if (criteria.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == criteria.Priority.Value);
        }

        if (criteria.DueDate.HasValue)
        {
            var dayStart = criteria.DueDate.Value.Date;
            var nextDay = dayStart.AddDays(1);
            query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value >= dayStart && t.DueDate.Value < nextDay);
        }
        else
        {
            if (criteria.DueFrom.HasValue)
            {
                var fromDate = criteria.DueFrom.Value.Date;
                query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value >= fromDate);
            }

            if (criteria.DueTo.HasValue)
            {
                var toExclusive = criteria.DueTo.Value.Date.AddDays(1);
                query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value < toExclusive);
            }
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var term = criteria.Search.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(term) ||
                (t.Description != null && t.Description.ToLower().Contains(term)));
        }

        return query;
    }

    private static IQueryable<TaskEntity> ApplySorting(
        IQueryable<TaskEntity> query,
        TaskSortField sortBy,
        bool sortDescending)
    {
        return sortBy switch
        {
            TaskSortField.DueDate => sortDescending
                ? query.OrderBy(t => t.DueDate == null).ThenByDescending(t => t.DueDate).ThenByDescending(t => t.Priority)
                : query.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate).ThenByDescending(t => t.Priority),
            TaskSortField.Priority => sortDescending
                ? query.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate == null).ThenBy(t => t.DueDate)
                : query.OrderBy(t => t.Priority).ThenBy(t => t.DueDate == null).ThenBy(t => t.DueDate),
            TaskSortField.CreatedDate => sortDescending
                ? query.OrderByDescending(t => t.CreatedAt)
                : query.OrderBy(t => t.CreatedAt),
            _ => query.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate).ThenByDescending(t => t.CreatedAt)
        };
    }
}
