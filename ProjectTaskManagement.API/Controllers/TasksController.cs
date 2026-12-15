using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.API.Authorization;
using ProjectTaskManagement.API.Extensions;
using ProjectTaskManagement.Services.DTOs.Tasks;
using ProjectTaskManagement.Services.Interfaces;

namespace ProjectTaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AuthorizationPolicies.EmployeeOrAbove)]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTasks(
        [FromQuery] TaskQueryDto query,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _taskService.GetTasksAsync(userId, userRole, query, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpGet("my")]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMyTasks(
        [FromQuery] TaskQueryDto query,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var tasks = await _taskService.GetMyTasksAsync(userId, query, cancellationToken);
        return Ok(tasks);
    }

    [HttpGet("project/{projectId:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTasksByProject(
        int projectId,
        [FromQuery] TaskQueryDto query,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _taskService.GetTasksByProjectAsync(projectId, userId, userRole, query, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskById(int id, CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _taskService.GetTaskByIdAsync(id, userId, userRole, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.ManagerOrAdmin)]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateTask(
        [FromBody] CreateTaskRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _taskService.CreateTaskAsync(userId, userRole, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToErrorActionResult(result);
        }

        return CreatedAtAction(nameof(GetTaskById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthorizationPolicies.ManagerOrAdmin)]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(
        int id,
        [FromBody] UpdateTaskRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _taskService.UpdateTaskAsync(id, userId, userRole, request, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpPatch("{taskId:int}/status")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTaskStatus(
        int taskId,
        [FromBody] UpdateTaskStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _taskService.UpdateTaskStatusAsync(taskId, userId, userRole, request, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthorizationPolicies.ManagerOrAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id, CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _taskService.DeleteTaskAsync(id, userId, userRole, cancellationToken);
        return result.IsSuccess ? NoContent() : this.ToErrorActionResult(result);
    }
}
