using BuildingBlocks.Application.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Shipments.Presentation.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException(
                "Cannot map a successful result to an error response.");

        var error = result.Errors.First();

        if (result.Errors.Any(x => x.Type != error.Type))
            throw new InvalidOperationException(
                "Cannot map mixed error types.");

        return error.Type switch
        {
            ErrorType.Validation => new BadRequestObjectResult(
                new ValidationProblemDetails(
                    result.Errors
                        .GroupBy(x => x.PropertyName ?? string.Empty)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Select(e => e.Message).ToArray()))
                {
                    Status = StatusCodes.Status400BadRequest
                }),

            ErrorType.NotFound => new NotFoundObjectResult(
                new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Not Found",
                    Detail = error.Message
                }),

            ErrorType.Conflict => new ConflictObjectResult(
                new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Conflict",
                    Detail = error.Message
                }),

            _ => throw new InvalidOperationException(
                "Unsupported error type.")
        };
    }
}