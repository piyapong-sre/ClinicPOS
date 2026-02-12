using Microsoft.AspNetCore.Mvc;
using Clinic.Application.Common;

namespace Clinic.WebApi.Controllers;

/// <summary>
/// Base controller with common functionality for all API controllers.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Converts a Result to an appropriate IActionResult.
    /// </summary>
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return HandleError(result.Error!);
    }

    /// <summary>
    /// Converts a Result (no value) to an appropriate IActionResult.
    /// </summary>
    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            return NoContent();
        }

        return HandleError(result.Error!);
    }

    /// <summary>
    /// Converts a Result to an appropriate IActionResult with 201 Created status.
    /// </summary>
    protected IActionResult HandleCreatedResult<T>(Result<T> result, string actionName, object routeValues)
    {
        if (result.IsSuccess)
        {
            return CreatedAtAction(actionName, routeValues, result.Value);
        }

        return HandleError(result.Error!);
    }

    private IActionResult HandleError(Error error)
    {
        var problemDetails = new ProblemDetails
        {
            Title = error.Code,
            Detail = error.Message,
            Type = GetErrorType(error.Code)
        };

        return error.Code switch
        {
            "NotFound" => NotFound(problemDetails),
            "ValidationFailed" => BadRequest(new ValidationProblemDetails(error.ValidationErrors ?? new Dictionary<string, string[]>())
            {
                Title = error.Code,
                Detail = error.Message,
                Type = GetErrorType(error.Code)
            }),
            "Conflict" => Conflict(problemDetails),
            "Unauthorized" => Unauthorized(problemDetails),
            "Forbidden" => StatusCode(StatusCodes.Status403Forbidden, problemDetails),
            _ => StatusCode(StatusCodes.Status500InternalServerError, problemDetails)
        };
    }

    private static string GetErrorType(string code) => code switch
    {
        "NotFound" => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
        "ValidationFailed" => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        "Conflict" => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
        "Unauthorized" => "https://tools.ietf.org/html/rfc7235#section-3.1",
        "Forbidden" => "https://tools.ietf.org/html/rfc7231#section-6.5.3",
        _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
    };
}
