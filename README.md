# DispatchHub

DispatchHub is a backend project for managing courier shipments, designed to support shipment registration, courier assignment, delivery tracking, and notifications.

The project is under active development using .NET 10, Modular Monolith, and Clean Architecture principles.

## Prerequisites

- .NET 10 SDK

## Getting Started

From the root directory of the repository, run:

```bash
dotnet restore
dotnet build
dotnet run --project src/DispatchHub.Api
```

The API address is displayed in the terminal when the application starts.

### Running with Docker

1. Create a `.env` file in the root directory of the repository based on `.env.example`.

2. Set the required database credentials:

   ```dotenv
   DB_USER=sa
   DB_PASSWORD=YourStrongPassword123!
   DB_NAME=DispatchHub
   ```

3. Build and start the containers:

   ```bash
   docker compose up --build -d
   ```

The API is available at `http://localhost:8080`.

Docker Compose automatically builds the API image, starts the SQL Server container, and configures the shared network and persistent storage. The API starts once SQL Server passes its health check.

To check the status of the containers, run:

```bash
docker compose ps
```

To stop the containers, run:

```bash
docker compose down
```

Database data is preserved between container restarts and recreations using a named Docker volume.

## Environment Variables

| Variable | Description |
|---|---|
| `DB_USER` | SQL Server login (default: sa) |
| `DB_PASSWORD` | SQL Server administrator password |
| `DB_NAME` | Application database name |

Database credentials are stored locally in the `.env` file,
which is excluded from version control. The `.env.example`
file provides a template for the required configuration.


## Running Tests

The solution contains separate xUnit projects for unit and integration tests.

To run all tests, execute the following command from the root directory of the repository:

```bash
dotnet test
```

To run only unit tests:

```bash
dotnet test tests/Modules/Shipments/Shipments.UnitTests
```

To run only integration tests:

```bash
dotnet test tests/Modules/Shipments/Shipments.IntegrationTests
```