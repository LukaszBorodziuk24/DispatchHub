using BuildingBlocks.Infrastructure;
using DispatchHub.Api.ExceptionHandlers;
using Scalar.AspNetCore;
using Shipments.Application;
using Shipments.Infrastructure;
using Shipments.Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddShipmentsPresentation();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration
                           .GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException(
                           "Database connection string is missing.");

builder.Services.AddShipmentsApplication();
builder.Services.AddShipmentsInfrastructure(connectionString);
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddBuildingBlocksInfrastructure();
var app = builder.Build();
app.UseExceptionHandler();
await app.Services.MigrateShipmentsDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();