using ProjectTaskManagement.Core.Entities;
using Task = System.Threading.Tasks.Task;

namespace ProjectTaskManagement.Core.Interfaces;

public interface INotificationRepository
{
    Task<IReadOnlyList<Notification>> GetByUserIdAsync(
        int userId,
        bool? unreadOnly = null,
        int? take = null,
        CancellationToken cancellationToken = default);

    Task<Notification?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default);

    Task<bool> ExistsSinceAsync(
        int userId,
        string type,
        int? taskId,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default);

    Task AddAsync(Notification notification, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<Notification> notifications, CancellationToken cancellationToken = default);

    Task MarkAllAsReadAsync(int userId, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
