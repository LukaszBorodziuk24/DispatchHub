using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Messaging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Messaging;

public sealed class MediatorPipelineTests
{
    [Fact]
    public async Task SendAsync_ShouldExecuteBehaviorsInRegistrationOrder()
    {
        var executionOrder = new List<string>();

        var services = new ServiceCollection();

        services.AddSingleton(executionOrder);

        services.AddScoped<
            IRequestHandler<TestRequest, string>, TestHandler>();

        services.AddScoped<
            IPipelineBehavior<TestRequest, string>, FirstBehavior>();

        services.AddScoped<
            IPipelineBehavior<TestRequest, string>, SecondBehavior>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var mediator = new Mediator(scope.ServiceProvider);

        var result = await mediator.SendAsync(
            new TestRequest(), CancellationToken.None);

        Assert.Equal("Success", result);

        Assert.Equal(new[]
        {
            "FirstBefore",
            "SecondBefore",
            "Handler",
            "SecondAfter",
            "FirstAfter"
        }, executionOrder);
    }

    [Fact]
    public async Task SendAsync_WhenBehaviorShortCircuits_ShouldNotInvokeHandler()
    {
        var executionOrder = new List<string>();

        var services = new ServiceCollection();

        services.AddSingleton(executionOrder);

        services.AddScoped<
            IRequestHandler<TestRequest, string>, TestHandler>();

        services.AddScoped<
            IPipelineBehavior<TestRequest, string>, ShortCircuitBehavior>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var mediator = new Mediator(scope.ServiceProvider);

        var result = await mediator.SendAsync(
            new TestRequest(), CancellationToken.None);

        Assert.Equal("Stopped", result);
        Assert.Empty(executionOrder);
    }

    [Fact]
    public async Task SendAsync_WithoutBehaviors_ShouldInvokeHandler()
    {
        var executionOrder = new List<string>();

        var services = new ServiceCollection();

        services.AddSingleton(executionOrder);

        services.AddScoped<
            IRequestHandler<TestRequest, string>, TestHandler>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var mediator = new Mediator(scope.ServiceProvider);

        var result = await mediator.SendAsync(
            new TestRequest(), CancellationToken.None);

        Assert.Equal("Success", result);
        Assert.Equal(new[] { "Handler" }, executionOrder);
    }

    public sealed record TestRequest : IRequest<string>;

    public sealed class TestHandler(List<string> executionOrder)
        : IRequestHandler<TestRequest, string>
    {
        public Task<string> HandleAsync(
            TestRequest request,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("Handler");

            return Task.FromResult("Success");
        }
    }

    public sealed class FirstBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestRequest, string>
    {
        public async Task<string> HandleAsync(
            TestRequest request,
            CancellationToken cancellationToken,
            Func<Task<string>> next)
        {
            executionOrder.Add("FirstBefore");

            var result = await next();

            executionOrder.Add("FirstAfter");

            return result;
        }
    }

    public sealed class SecondBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestRequest, string>
    {
        public async Task<string> HandleAsync(
            TestRequest request,
            CancellationToken cancellationToken,
            Func<Task<string>> next)
        {
            executionOrder.Add("SecondBefore");

            var result = await next();

            executionOrder.Add("SecondAfter");

            return result;
        }
    }

    public sealed class ShortCircuitBehavior
        : IPipelineBehavior<TestRequest, string>
    {
        public Task<string> HandleAsync(
            TestRequest request,
            CancellationToken cancellationToken,
            Func<Task<string>> next)
        {
            return Task.FromResult("Stopped");
        }
    }
    [Theory]
    [InlineData("Jan", true)]
    [InlineData("", false)]
    public async Task SendAsync_ShouldExecuteRegisteredValidationBehavior(
        string name, bool expectedSuccess)
    {
        var executionOrder = new List<string>();
        var services = new ServiceCollection();

        services.AddSingleton(executionOrder);
        services.AddBuildingBlocksInfrastructure();

        services.AddScoped<
            IRequestHandler<ValidatedRequest, Result<string>>,
            ValidatedHandler>();

        services.AddScoped<
            IValidator<ValidatedRequest>,
            RequestValidator>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var result = await mediator.SendAsync(
            new ValidatedRequest(name), CancellationToken.None);

        Assert.Equal(expectedSuccess, result.IsSuccess);

        if (expectedSuccess)
        {
            Assert.Equal("Jan", result.Value);
            Assert.Single(executionOrder);
        }
        else
        {
            Assert.Empty(executionOrder);
            Assert.Equal(ErrorType.Validation, Assert.Single(result.Errors).Type);
        }
    }

    [Fact]
    public async Task SendAsync_WithNonResultResponse_ShouldSkipValidationBehavior()
    {
        var executionOrder = new List<string>();
        var services = new ServiceCollection();

        services.AddSingleton(executionOrder);
        services.AddBuildingBlocksInfrastructure();

        services.AddScoped<
            IRequestHandler<TestRequest, string>, TestHandler>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var result = await mediator.SendAsync(
            new TestRequest(), CancellationToken.None);

        Assert.Equal("Success", result);
        Assert.Equal(new[] { "Handler" }, executionOrder);
    }

    public sealed record ValidatedRequest(string Name)
        : IRequest<Result<string>>;

    public sealed class ValidatedHandler(List<string> executionOrder)
        : IRequestHandler<ValidatedRequest, Result<string>>
    {
        public Task<Result<string>> HandleAsync(
            ValidatedRequest request,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("Handler");

            return Task.FromResult(Result<string>.Success(request.Name));
        }
    }

    public sealed class RequestValidator : AbstractValidator<ValidatedRequest>
    {
        public RequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }    
}