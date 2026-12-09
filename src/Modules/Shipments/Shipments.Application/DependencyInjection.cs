using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Shipments.Application.Shipments.Commands.CreateShipment;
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

        services.AddScoped<IPricingStrategy, StandardPricingStrategy>();
        services.AddScoped<IPricingStrategy, ExpressPricingStrategy>();

        return services;
    }
}