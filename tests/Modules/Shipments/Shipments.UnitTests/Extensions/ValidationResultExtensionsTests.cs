using BuildingBlocks.Application.Results;
using FluentValidation.Results;
using Shipments.Application.Shipments.Extensions;

namespace Shipments.UnitTests.Extensions;

public sealed class ValidationResultExtensionsTests
{
    [Fact]
    public void ToErrors_ShouldMapValidationFailures()
    {
        var validation = new ValidationResult(new[]
        {
            new ValidationFailure("Weight", "Invalid weight")
            {
                ErrorCode = "InvalidWeight"
            },
            new ValidationFailure("Length", "Invalid length")
            {
                ErrorCode = "InvalidLength"
            }
        });

        var errors = validation.ToErrors();

        Assert.Equal(2, errors.Length);

        Assert.Equal("InvalidWeight", errors[0].Code);
        Assert.Equal("Invalid weight", errors[0].Message);
        Assert.Equal("Weight", errors[0].PropertyName);

        Assert.Equal("InvalidLength", errors[1].Code);
        Assert.Equal("Invalid length", errors[1].Message);
        Assert.Equal("Length", errors[1].PropertyName);

        Assert.All(errors, error =>
            Assert.Equal(ErrorType.Validation, error.Type));
    }

    [Fact]
    public void ToErrors_WithoutValidationFailures_ShouldReturnEmptyArray()
    {
        var validation = new ValidationResult();

        var errors = validation.ToErrors();

        Assert.Empty(errors);
    }
}