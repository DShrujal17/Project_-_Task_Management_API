using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.Services.Common;

namespace ProjectTaskManagement.API.Extensions;

public static class ServiceResultExtensions
{
    public static IActionResult ToErrorActionResult(this ControllerBase controller, ServiceResult result)
    {
        var payload = new { message = result.ErrorMessage };

        return result.ErrorType switch
        {
            ServiceErrorType.Validation => controller.BadRequest(payload),
            ServiceErrorType.Forbidden => controller.StatusCode(StatusCodes.Status403Forbidden, payload),
            ServiceErrorType.NotFound => controller.NotFound(payload),
            ServiceErrorType.Conflict => controller.Conflict(payload),
            _ => controller.BadRequest(payload)
        };
    }
}
