using Applications.Shared;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers.Common;

public static class ActionResultExtensions
{
    public static IActionResult ToActionResult(this OperationResult result)
    {
        if (result.IsSuccess) return new NoContentResult();
        return HandleError(result.ErrorType, result.Error!);
    }

    public static IActionResult ToActionResult<T>(this OperationResult<T> result, string? actionName = null, object? routeValues = null)
    {
        if (!result.IsSuccess) return HandleError(result.ErrorType, result.Error!);

        return actionName == null
            ? new OkObjectResult(result.Data)
            : new CreatedAtActionResult(actionName!, null, routeValues, result.Data);
    }

    private static IActionResult HandleError(ErrorType errorType, string error)
    {
        return errorType switch
        {
            ErrorType.NotFound => new NotFoundObjectResult(error),
            ErrorType.BadRequest => new BadRequestObjectResult(error),
            ErrorType.Conflict => new ConflictObjectResult(error),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(error),
            _ => new ObjectResult(error) { StatusCode = 500 }
        };
    }
}