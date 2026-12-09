using Microsoft.Extensions.DependencyInjection;
using Shipments.Presentation.Controllers;

namespace Shipments.Presentation;

public static class DependencyInjection
{
    public static IMvcBuilder AddShipmentsPresentation(
        this IMvcBuilder builder)
    {
        return builder.AddApplicationPart(
            typeof(ShipmentsController).Assembly);
    }
}