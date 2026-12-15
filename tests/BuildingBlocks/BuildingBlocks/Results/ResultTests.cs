using BuildingBlocks.Application.Results;
using Xunit;

namespace BuildingBlocks.UnitTests.Results;

public sealed class ResultTests
{
    private static Error CreateError() =>
        new("Test.Error", "Test message", ErrorType.Validation);

    [Fact]
    public void Success_ShouldReturnSuccessfulResult()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Failure_ShouldReturnFailedResult()
    {
        var error = CreateError();

        var result = Result.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, Assert.Single(result.Errors));
    }

    [Fact]
    public void Failure_ShouldSupportMultipleErrors()
    {
        var errors = new[]
        {
            CreateError(),
            new Error("Test.Conflict", "Conflict", ErrorType.Conflict)
        };

        var result = Result.Failure(errors);

        Assert.Equal(errors, result.Errors.ToArray());
    }

    [Fact]
    public void Failure_WithoutErrors_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => Result.Failure());
    }

    [Fact]
    public void Failure_WithNullArray_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Result.Failure(null!));
    }

    [Fact]
    public void Failure_WithNullError_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            Result.Failure(new Error[] { null! }));
    }

    [Fact]
    public void Failure_ShouldCopyErrors()
    {
        var error = CreateError();
        var errors = new[] { error };

        var result = Result.Failure(errors);

        errors[0] = new Error(
            "Other.Error", "Other message", ErrorType.Conflict);

        Assert.Equal(error, Assert.Single(result.Errors));
    }
}