using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Core.Interfaces;
using ProjectTaskManagement.Infrastructure.Data;
using Task = System.Threading.Tasks.Task;

namespace ProjectTaskManagement.Infrastructure.Repositories;

public class TaskCommentRepository : ITaskCommentRepository
{
    private readonly ApplicationDbContext _context;

    public TaskCommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TaskComment>> GetByTaskIdAsync(int taskId, CancellationToken cancellationToken = default)
    {
        return await _context.TaskComments
            .AsNoTracking()
            .Include(tc => tc.User)
            .Where(tc => tc.TaskId == taskId)
            .OrderBy(tc => tc.CreatedAt)
            .ThenBy(tc => tc.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskComment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TaskComments
            .Include(tc => tc.User)
            .FirstOrDefaultAsync(tc => tc.Id == id, cancellationToken);
    }

    public async Task AddAsync(TaskComment comment, CancellationToken cancellationToken = default)
    {
        await _context.TaskComments.AddAsync(comment, cancellationToken);
    }

    public void Remove(TaskComment comment)
    {
        _context.TaskComments.Remove(comment);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
