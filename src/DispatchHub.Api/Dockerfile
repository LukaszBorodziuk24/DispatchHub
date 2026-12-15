FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/DispatchHub.Api/DispatchHub.Api.csproj", "src/DispatchHub.Api/"]
COPY ["src/Modules/Shipments/Shipments.Domain/Shipments.Domain.csproj", "src/Modules/Shipments/Shipments.Domain/"]
COPY ["src/Modules/Shipments/Shipments.Application/Shipments.Application.csproj", "src/Modules/Shipments/Shipments.Application/"]
COPY ["src/Modules/Shipments/Shipments.Presentation/Shipments.Presentation.csproj", "src/Modules/Shipments/Shipments.Presentation/"]
COPY ["src/Modules/Shipments/Shipments.Infrastructure/Shipments.Infrastructure.csproj", "src/Modules/Shipments/Shipments.Infrastructure/"]
COPY ["src/BuildingBlocks/BuildingBlocks.Application/BuildingBlocks.Application.csproj", "src/BuildingBlocks/BuildingBlocks.Application/"]
COPY ["src/BuildingBlocks/BuildingBlocks.Infrastructure/BuildingBlocks.Infrastructure.csproj", "src/BuildingBlocks/BuildingBlocks.Infrastructure/"]
RUN dotnet restore "src/DispatchHub.Api/DispatchHub.Api.csproj"
COPY . .
WORKDIR "/src/src/DispatchHub.Api"
RUN dotnet build "./DispatchHub.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DispatchHub.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DispatchHub.Api.dll"]
