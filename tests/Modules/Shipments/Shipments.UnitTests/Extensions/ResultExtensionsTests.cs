using BuildingBlocks.Application.Results;
using Microsoft.AspNetCore.Mvc;
using Shipments.Presentation.Extensions;

namespace Shipments.UnitTests.Extensions;

public sealed class ResultExtensionsTests
{
    [Fact]
    public void ToActionResult_WithValidationErrors_ShouldReturn400()
    {
        var result = Result.Failure(
            new Error("Weight.Invalid", "Invalid weight",
                ErrorType.Validation, "Weight"),
            new Error("Weight.Required", "Weight is required",
                ErrorType.Validation, "Weight"),
            new Error("Length.Invalid", "Invalid length",
                ErrorType.Validation, "Length"));

        var response = result.ToActionResult();

        var badRequest = Assert.IsType<BadRequestObjectResult>(response);

        Assert.Equal(400, badRequest.StatusCode);

        var details = Assert.IsType<ValidationProblemDetails>(
            badRequest.Value);

        Assert.Equal(400, details.Status);
        Assert.Equal(2, details.Errors.Count);

        Assert.Equal(
            new[] { "Invalid weight", "Weight is required" },
            details.Errors["Weight"]);

        Assert.Equal(
            new[] { "Invalid length" },
            details.Errors["Length"]);
    }

    [Fact]
    public void ToActionResult_WithNotFoundError_ShouldReturn404()
    {
        var result = Result.Failure(
            new Error("Shipment.NotFound", "Shipment was not found.",
                ErrorType.NotFound));

        var response = result.ToActionResult();

        var notFound = Assert.IsType<NotFoundObjectResult>(response);

        Assert.Equal(404, notFound.StatusCode);

        var details = Assert.IsType<ProblemDetails>(notFound.Value);

        Assert.Equal(404, details.Status);
        Assert.Equal("Shipment was not found.", details.Detail);
    }

    [Fact]
    public void ToActionResult_WithConflictError_ShouldReturn409()
    {
        var result = Result.Failure(
            new Error("Shipment.Conflict", "Shipment cannot be cancelled.",
                ErrorType.Conflict));

        var response = result.ToActionResult();

        var conflict = Assert.IsType<ConflictObjectResult>(response);

        Assert.Equal(409, conflict.StatusCode);

        var details = Assert.IsType<ProblemDetails>(conflict.Value);

        Assert.Equal(409, details.Status);
        Assert.Equal("Shipment cannot be cancelled.", details.Detail);
    }

    [Fact]
    public void ToActionResult_WithSuccessfulResult_ShouldThrow()
    {
        var result = Result.Success();

        Assert.Throws<InvalidOperationException>(() =>
            result.ToActionResult());
    }

    [Fact]
    public void ToActionResult_WithMixedErrorTypes_ShouldThrow()
    {
        var result = Result.Failure(
            new Error("Test.Validation", "Invalid value",
                ErrorType.Validation),
            new Error("Test.NotFound", "Not found",
                ErrorType.NotFound));

        Assert.Throws<InvalidOperationException>(() =>
            result.ToActionResult());
    }

    [Fact]
    public void ToActionResult_WithUnsupportedErrorType_ShouldThrow()
    {
        var result = Result.Failure(
            new Error("Test.Error", "Unsupported error",
                (ErrorType)999));

        Assert.Throws<InvalidOperationException>(() =>
            result.ToActionResult());
    }
}