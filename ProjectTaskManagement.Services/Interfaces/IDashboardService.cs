using ProjectTaskManagement.Core.Enums;
using ProjectTaskManagement.Services.DTOs.Dashboard;

namespace ProjectTaskManagement.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(int currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
}
