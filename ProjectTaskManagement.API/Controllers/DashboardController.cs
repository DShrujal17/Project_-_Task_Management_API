using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.API.Authorization;
using ProjectTaskManagement.Services.DTOs.Dashboard;
using ProjectTaskManagement.Services.Interfaces;

namespace ProjectTaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AuthorizationPolicies.EmployeeOrAbove)]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        if (!User.TryGetCurrentUser(out var userId, out var userRole))
        {
            return Unauthorized();
        }

        var summary = await _dashboardService.GetSummaryAsync(userId, userRole, cancellationToken);
        return Ok(summary);
    }
}
