using BuildingBlocks.Application.Results;
using Xunit;

namespace BuildingBlocks.UnitTests.Results;

public sealed class ResultTTests
{
    [Fact]
    public void Success_ShouldContainValue()
    {
        var result = Result<string>.Success("Test");

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Empty(result.Errors);
        Assert.Equal("Test", result.Value);
    }

    [Fact]
    public void Success_WithValueType_ShouldContainValue()
    {
        var result = Result<int>.Success(0);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void Success_WithNullValue_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Result<string?>.Success(null));
    }

    [Fact]
    public void Failure_ShouldContainError()
    {
        var error = new Error(
            "Test.NotFound", "Not found", ErrorType.NotFound);

        var result = Result<string>.Failure(error);

        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(error, Assert.Single(result.Errors));
    }

    [Fact]
    public void Failure_WithoutErrors_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            Result<string>.Failure());
    }

    [Fact]
    public void Failure_WhenAccessingValue_ShouldThrow()
    {
        var result = Result<string>.Failure(
            new Error("Test.Error", "Error", ErrorType.Conflict));

        Assert.Throws<InvalidOperationException>(() =>
        {
            _ = result.Value;
        });
    }
}