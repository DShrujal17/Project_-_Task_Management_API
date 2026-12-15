using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.API.Authorization;
using ProjectTaskManagement.API.Extensions;
using ProjectTaskManagement.Services.DTOs.Projects;
using ProjectTaskManagement.Services.Interfaces;

namespace ProjectTaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AuthorizationPolicies.EmployeeOrAbove)]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProjects(CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var projects = await _projectService.GetProjectsAsync(userId, userRole, cancellationToken);
        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectById(int id, CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _projectService.GetProjectByIdAsync(id, userId, userRole, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.ManagerOrAdmin)]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateProjectRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _projectService.CreateProjectAsync(userId, userRole, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToErrorActionResult(result);
        }

        return CreatedAtAction(nameof(GetProjectById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthorizationPolicies.ManagerOrAdmin)]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProject(
        int id,
        [FromBody] UpdateProjectRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _projectService.UpdateProjectAsync(id, userId, userRole, request, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthorizationPolicies.ManagerOrAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProject(int id, CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _projectService.DeleteProjectAsync(id, userId, userRole, cancellationToken);
        return result.IsSuccess ? NoContent() : this.ToErrorActionResult(result);
    }

    [HttpGet("{projectId:int}/members")]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectMemberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectMembers(int projectId, CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _projectService.GetProjectMembersAsync(projectId, userId, userRole, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }

    [HttpPost("{projectId:int}/members")]
    [Authorize(Policy = AuthorizationPolicies.ManagerOrAdmin)]
    [ProducesResponseType(typeof(ProjectMemberDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddProjectMember(
        int projectId,
        [FromBody] AddProjectMemberRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _projectService.AddProjectMemberAsync(projectId, userId, userRole, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToErrorActionResult(result);
        }

        return CreatedAtAction(nameof(GetProjectMembers), new { projectId }, result.Data);
    }

    [HttpDelete("{projectId:int}/members/{userId:int}")]
    [Authorize(Policy = AuthorizationPolicies.ManagerOrAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveProjectMember(
        int projectId,
        int userId,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var currentUserId, out var currentUserRole))
        {
            return Unauthorized();
        }

        var result = await _projectService.RemoveProjectMemberAsync(projectId, userId, currentUserId, currentUserRole, cancellationToken);
        return result.IsSuccess ? NoContent() : this.ToErrorActionResult(result);
    }

    [HttpGet("progress")]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectProgressDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProjectsProgress(CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var progress = await _projectService.GetProjectsProgressAsync(userId, userRole, cancellationToken);
        return Ok(progress);
    }

    [HttpGet("{projectId:int}/progress")]
    [ProducesResponseType(typeof(ProjectProgressDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectProgress(int projectId, CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var result = await _projectService.GetProjectProgressByIdAsync(projectId, userId, userRole, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : this.ToErrorActionResult(result);
    }
}
