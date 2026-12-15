using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Shipments.Application.Shipments.Commands.CreateShipment;
using Shipments.Application.Shipments.Queries.GetShipmentById;
using Shipments.Application.Shipments.Queries.GetShipments;
using Shipments.Domain.Shipments.Pricing;

namespace Shipments.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddShipmentsApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateShipmentCommandHandler>();

        services.AddScoped<IValidator<CreateShipmentCommand>,
            CreateShipmentCommandValidator>();

        services.AddScoped<ShipmentPricingService>();
        
        services.AddScoped<GetShipmentByIdQueryHandler>();
        services.AddScoped<GetShipmentsQueryHandler>();

        services.AddScoped<
            IValidator<GetShipmentByIdQuery>,
            GetShipmentByIdQueryValidator>();

        services.AddScoped<
            IValidator<GetShipmentsQuery>,
            GetShipmentsQueryValidator>();

        services.AddScoped<IPricingStrategy, StandardPricingStrategy>();
        services.AddScoped<IPricingStrategy, ExpressPricingStrategy>();
        
        services
            .AddScoped<IRequestHandler<CreateShipmentCommand, Result<CreateShipmentResult>>, CreateShipmentCommandHandler>();
        services
            .AddScoped<IRequestHandler<GetShipmentByIdQuery, Result<GetShipmentByIdResult>>, GetShipmentByIdQueryHandler>();
        services
            .AddScoped<IRequestHandler<GetShipmentsQuery, Result<GetShipmentsQueryResult>>, GetShipmentsQueryHandler>();

        return services;
    }
}