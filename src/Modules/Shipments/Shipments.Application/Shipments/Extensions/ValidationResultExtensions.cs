using BuildingBlocks.Application.Results;
using FluentValidation.Results;

namespace Shipments.Application.Shipments.Extensions;

public static class ValidationResultExtensions
{
    public static Error[] ToErrors(this ValidationResult validation)
        => validation.Errors
            .Select(x => new Error(
                x.ErrorCode,
                x.ErrorMessage,
                ErrorType.Validation,
                x.PropertyName))
            .ToArray();
}