using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using BuildingBlocks.Infrastructure.Behaviors;
using FluentValidation;

namespace BuildingBlocks.Behaviors;

public sealed class ValidationBehaviorTests
{
    [Fact]
    public async Task HandleAsync_WithValidRequest_ShouldInvokeNext()
    {
        var behavior =
            new ValidationBehavior<TestRequest, Result<string>>(
                new IValidator<TestRequest>[]
                {
                    new NameValidator()
                });

        var nextCalled = false;

        var result = await behavior.HandleAsync(
            new TestRequest("Jan"),
            CancellationToken.None,
            () =>
            {
                nextCalled = true;
                return Task.FromResult(Result<string>.Success("Success"));
            });

        Assert.True(nextCalled);
        Assert.True(result.IsSuccess);
        Assert.Equal("Success", result.Value);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidRequest_ShouldNotInvokeNext()
    {
        var behavior =
            new ValidationBehavior<TestRequest, Result<string>>(
                new IValidator<TestRequest>[]
                {
                    new NameValidator()
                });

        var nextCalled = false;

        var result = await behavior.HandleAsync(
            new TestRequest(""),
            CancellationToken.None,
            () =>
            {
                nextCalled = true;
                return Task.FromResult(Result<string>.Success("Success"));
            });

        Assert.False(nextCalled);
        Assert.True(result.IsFailure);

        var error = Assert.Single(result.Errors);

        Assert.Equal(ErrorType.Validation, error.Type);
        Assert.Equal("Name", error.PropertyName);
    }

    [Fact]
    public async Task HandleAsync_WithoutValidators_ShouldInvokeNext()
    {
        var behavior =
            new ValidationBehavior<TestRequest, Result<string>>(
                Array.Empty<IValidator<TestRequest>>());

        var nextCalled = false;

        var result = await behavior.HandleAsync(
            new TestRequest(""),
            CancellationToken.None,
            () =>
            {
                nextCalled = true;
                return Task.FromResult(Result<string>.Success("Success"));
            });

        Assert.True(nextCalled);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task HandleAsync_WithMultipleValidators_ShouldCollectAllErrors()
    {
        var behavior =
            new ValidationBehavior<TestRequest, Result<string>>(
                new IValidator<TestRequest>[]
                {
                    new NameValidator(),
                    new NameLengthValidator()
                });

        var result = await behavior.HandleAsync(
            new TestRequest(""),
            CancellationToken.None,
            () => throw new InvalidOperationException(
                "Next should not be invoked."));

        Assert.True(result.IsFailure);
        Assert.Equal(2, result.Errors.Count);

        Assert.All(result.Errors, error =>
            Assert.Equal(ErrorType.Validation, error.Type));
    }

    [Fact]
    public async Task HandleAsync_ShouldSupportNonGenericResult()
    {
        var behavior =
            new ValidationBehavior<NonGenericRequest, Result>(
                new IValidator<NonGenericRequest>[]
                {
                    new NonGenericRequestValidator()
                });

        var result = await behavior.HandleAsync(
            new NonGenericRequest(""),
            CancellationToken.None,
            () => throw new InvalidOperationException(
                "Next should not be invoked."));

        Assert.True(result.IsFailure);
        Assert.Single(result.Errors);
    }

    public sealed record TestRequest(string Name)
        : IRequest<Result<string>>;

    public sealed record NonGenericRequest(string Name)
        : IRequest<Result>;

    public sealed class NameValidator : AbstractValidator<TestRequest>
    {
        public NameValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }

    public sealed class NameLengthValidator : AbstractValidator<TestRequest>
    {
        public NameLengthValidator()
        {
            RuleFor(x => x.Name).MinimumLength(3);
        }
    }

    public sealed class NonGenericRequestValidator
        : AbstractValidator<NonGenericRequest>
    {
        public NonGenericRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }
    [Fact]
    public async Task HandleAsync_ShouldPropagateCancellationToken()
    {
        using var cts = new CancellationTokenSource();

        var receivedToken = CancellationToken.None;
        var validator = new InlineValidator<TestRequest>();

        validator.RuleFor(x => x.Name)
            .MustAsync((_, token) =>
            {
                receivedToken = token;
                return Task.FromResult(true);
            });

        var behavior =
            new ValidationBehavior<TestRequest, Result<string>>(
                new[] { validator });

        await behavior.HandleAsync(
            new TestRequest("Jan"),
            cts.Token,
            () => Task.FromResult(Result<string>.Success("Success")));

        Assert.Equal(cts.Token, receivedToken);
    }

    [Fact]
    public async Task HandleAsync_ShouldPropagateExceptionFromNext()
    {
        var behavior =
            new ValidationBehavior<TestRequest, Result<string>>(
                Array.Empty<IValidator<TestRequest>>());

        var exception = new InvalidOperationException("Handler failure");

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(
            () => behavior.HandleAsync(
                new TestRequest("Jan"),
                CancellationToken.None,
                () => Task.FromException<Result<string>>(exception)));

        Assert.Same(exception, thrown);
    }
}