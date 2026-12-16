using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.API.Authorization;
using ProjectTaskManagement.API.Extensions;
using ProjectTaskManagement.Services.DTOs.Notifications;
using ProjectTaskManagement.Services.Interfaces;

namespace ProjectTaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AuthorizationPolicies.EmployeeOrAbove)]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyNotifications(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int? take = null,
        CancellationToken cancellationToken = default)
    {
        if (!User.TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized();
        }

        var notifications = await _notificationService.GetMyNotificationsAsync(userId, unreadOnly, take, cancellationToken);
        return Ok(notifications);
    }

    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(NotificationUnreadCountDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized();
        }

        var count = await _notificationService.GetUnreadCountAsync(userId, cancellationToken);
        return Ok(count);
    }

    [HttpPatch("{id:int}/read")]
    [ProducesResponseType(typeof(NotificationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized();
        }

        var result = await _notificationService.MarkAsReadAsync(id, userId, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpPatch("read-all")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized();
        }

        await _notificationService.MarkAllAsReadAsync(userId, cancellationToken);
        return NoContent();
    }
}
