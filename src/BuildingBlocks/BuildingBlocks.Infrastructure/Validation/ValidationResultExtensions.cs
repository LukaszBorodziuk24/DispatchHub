using BuildingBlocks.Application.Results;
using FluentValidation.Results;

namespace BuildingBlocks.Infrastructure.Validation;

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