using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.API.Authorization;
using ProjectTaskManagement.API.Extensions;
using ProjectTaskManagement.Services.DTOs.Comments;
using ProjectTaskManagement.Services.Interfaces;

namespace ProjectTaskManagement.API.Controllers;

[ApiController]
[Route("api/tasks/{taskId:int}/comments")]
[Authorize(Policy = AuthorizationPolicies.EmployeeOrAbove)]
public class TaskCommentsController : ControllerBase
{
    private readonly ITaskCommentService _commentService;

    public TaskCommentsController(ITaskCommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskCommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetComments(int taskId, CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _commentService.GetCommentsByTaskIdAsync(taskId, userId, userRole, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskCommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddComment(
        int taskId,
        [FromBody] CreateTaskCommentRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _commentService.AddCommentAsync(taskId, userId, userRole, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToErrorActionResult(result);
        }

        return CreatedAtAction(nameof(GetComments), new { taskId }, result.Data);
    }

    [HttpDelete("{commentId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteComment(
        int taskId,
        int commentId,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _commentService.DeleteCommentAsync(taskId, commentId, userId, userRole, cancellationToken);
        return result.IsSuccess ? NoContent() : this.ToErrorActionResult(result);
    }
}
