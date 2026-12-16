using BuildingBlocks.Application.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure.Messaging;

public class Mediator(IServiceProvider serviceProvider): IMediator
{
    public Task<TResponse> SendAsync<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();
        var responseType = typeof(TResponse);

        var handlerType = typeof(IRequestHandler<,>)
            .MakeGenericType(requestType, responseType);

        var handler = serviceProvider.GetRequiredService(handlerType);

        var behaviorType = typeof(IPipelineBehavior<,>)
            .MakeGenericType(requestType, responseType);

        var behaviors = serviceProvider.GetServices(behaviorType);

        Func<Task<TResponse>> next = () =>
            ((dynamic)handler).HandleAsync(
                (dynamic)request, cancellationToken);

        foreach (var behavior in behaviors.Reverse())
        {
            var currentNext = next;

            next = () => ((dynamic)behavior!).HandleAsync(
                (dynamic)request,
                cancellationToken,
                currentNext);
        }

        return next();
    }
}