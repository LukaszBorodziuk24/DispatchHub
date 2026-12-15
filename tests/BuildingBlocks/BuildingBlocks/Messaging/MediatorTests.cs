using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using BuildingBlocks.Infrastructure.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BuildingBlocks.UnitTests.Messaging;

public sealed class MediatorTests
{
    [Fact]
    public async Task SendAsync_ShouldInvokeCorrectHandler()
    {
        using var provider = new ServiceCollection()
            .AddScoped<IRequestHandler<TestRequest, string>, TestHandler>()
            .BuildServiceProvider();

        using var scope = provider.CreateScope();

        var mediator = new Mediator(scope.ServiceProvider);

        var result = await mediator.SendAsync(
            new TestRequest("Hello"),
            CancellationToken.None);

        Assert.Equal("Hello", result);
    }

    [Fact]
    public async Task SendAsync_ShouldResolveDifferentHandlers()
    {
        using var provider = new ServiceCollection()
            .AddScoped<IRequestHandler<TestRequest, string>, TestHandler>()
            .AddScoped<IRequestHandler<NumberRequest, int>, NumberHandler>()
            .BuildServiceProvider();

        using var scope = provider.CreateScope();

        var mediator = new Mediator(scope.ServiceProvider);

        var text = await mediator.SendAsync(
            new TestRequest("Hello"),
            CancellationToken.None);

        var number = await mediator.SendAsync(
            new NumberRequest(42),
            CancellationToken.None);

        Assert.Equal("Hello", text);
        Assert.Equal(42, number);
    }

    [Fact]
    public async Task SendAsync_ShouldPropagateCancellationToken()
    {
        using var provider = new ServiceCollection()
            .AddScoped<
                IRequestHandler<TokenRequest, CancellationToken>,
                TokenHandler>()
            .BuildServiceProvider();

        using var scope = provider.CreateScope();
        using var cts = new CancellationTokenSource();

        var mediator = new Mediator(scope.ServiceProvider);

        var result = await mediator.SendAsync(
            new TokenRequest(), cts.Token);

        Assert.Equal(cts.Token, result);
    }

    [Fact]
    public async Task SendAsync_WithMissingHandler_ShouldThrow()
    {
        using var provider = new ServiceCollection()
            .BuildServiceProvider();

        var mediator = new Mediator(provider);

        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await mediator.SendAsync(
                new TestRequest("Hello"),
                CancellationToken.None));
    }

    [Fact]
    public async Task SendAsync_WithNullRequest_ShouldThrow()
    {
        using var provider = new ServiceCollection()
            .BuildServiceProvider();

        var mediator = new Mediator(provider);

        await Assert.ThrowsAsync<ArgumentNullException>(
            async () => await mediator.SendAsync<string>(
                null!, CancellationToken.None));
    }

    [Fact]
    public async Task SendAsync_ShouldPropagateHandlerException()
    {
        using var provider = new ServiceCollection()
            .AddScoped<
                IRequestHandler<FailingRequest, string>,
                FailingHandler>()
            .BuildServiceProvider();

        using var scope = provider.CreateScope();

        var mediator = new Mediator(scope.ServiceProvider);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await mediator.SendAsync(
                new FailingRequest(),
                CancellationToken.None));

        Assert.Equal("Handler failure", exception.Message);
    }

    [Fact]
    public async Task SendAsync_ShouldSupportResultPattern()
    {
        using var provider = new ServiceCollection()
            .AddScoped<
                IRequestHandler<ResultRequest, Result<string>>,
                ResultHandler>()
            .BuildServiceProvider();

        using var scope = provider.CreateScope();

        var mediator = new Mediator(scope.ServiceProvider);

        var result = await mediator.SendAsync(
            new ResultRequest(),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Success", result.Value);
    }

    public sealed record TestRequest(string Value)
        : IRequest<string>;

    public sealed class TestHandler
        : IRequestHandler<TestRequest, string>
    {
        public Task<string> HandleAsync(
            TestRequest request,
            CancellationToken cancellationToken)
            => Task.FromResult(request.Value);
    }

    public sealed record NumberRequest(int Value)
        : IRequest<int>;

    public sealed class NumberHandler
        : IRequestHandler<NumberRequest, int>
    {
        public Task<int> HandleAsync(
            NumberRequest request,
            CancellationToken cancellationToken)
            => Task.FromResult(request.Value);
    }

    public sealed record TokenRequest
        : IRequest<CancellationToken>;

    public sealed class TokenHandler
        : IRequestHandler<TokenRequest, CancellationToken>
    {
        public Task<CancellationToken> HandleAsync(
            TokenRequest request,
            CancellationToken cancellationToken)
            => Task.FromResult(cancellationToken);
    }

    public sealed record FailingRequest
        : IRequest<string>;

    public sealed class FailingHandler
        : IRequestHandler<FailingRequest, string>
    {
        public Task<string> HandleAsync(
            FailingRequest request,
            CancellationToken cancellationToken)
            => Task.FromException<string>(
                new InvalidOperationException("Handler failure"));
    }

    public sealed record ResultRequest
        : IRequest<Result<string>>;

    public sealed class ResultHandler
        : IRequestHandler<ResultRequest, Result<string>>
    {
        public Task<Result<string>> HandleAsync(
            ResultRequest request,
            CancellationToken cancellationToken)
            => Task.FromResult(Result<string>.Success("Success"));
    }
}