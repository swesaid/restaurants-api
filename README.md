# Restaurants API

[![Restaurants API CI](https://github.com/swesaid/restaurants-api/actions/workflows/ci.yml/badge.svg)](https://github.com/swesaid/restaurants-api/actions/workflows/ci.yml)

A REST API for managing restaurants, their dishes and users, built with ASP.NET Core and .NET 11. It uses EF Core with SQL Server, ASP.NET Core Identity, MediatR, FluentValidation, AutoMapper and Serilog.

## Project structure

| Project | Purpose |
|---|---|
| `src/Restaurants.API` | Controllers, middleware, Swagger and application startup |
| `src/Restaurants.Application` | Commands, queries, validators, DTOs and mappings |
| `src/Restaurants.Domain` | Entities, constants and interfaces |
| `src/Restaurants.Infrastructure` | EF Core, migrations, repositories, authorization and data seeding |
| `tests/Restaurants.Tests` | Unit tests |
| `tests/Restaurants.IntegrationTests` | Integration tests against a real SQL Server in Docker |

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/). On Apple Silicon, turn on Rosetta in its settings, because SQL Server runs as an amd64 image.

Run all commands below from the repository root.

## Getting started

### 1. Start the local services

```bash
docker compose up -d
```

| Service | Address | Purpose |
|---|---|---|
| SQL Server | `localhost:1433` | Database |
| Seq | http://localhost:5341 | Log viewer |
| Azurite | `localhost:10000` | Azure Blob Storage emulator (not used by the API yet) |

### 2. Add the development settings

Create `src/Restaurants.API/appsettings.Development.json`. Git ignores this file, so every developer needs their own copy. The password matches the one in `docker-compose.yml`.

```json
{
  "ConnectionStrings": {
    "RestaurantsDb": "Server=localhost,1433;Database=RestaurantsDb;User Id=sa;Password=strongp@sswd123;TrustServerCertificate=True"
  },
  "Serilog": {
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "Seq", "Args": { "serverUrl": "http://localhost:5341" } }
    ]
  }
}
```

### 3. Create the database

```bash
dotnet tool restore
dotnet ef database update --project src/Restaurants.Infrastructure --startup-project src/Restaurants.API
```

### 4. Run the API

```bash
dotnet run --project src/Restaurants.API
```

Open Swagger at http://localhost:5215/swagger.

To use HTTPS (https://localhost:7007), trust the development certificate once and choose the `https` profile:

```bash
dotnet dev-certs https --trust
dotnet run --project src/Restaurants.API --launch-profile https
```

To restart automatically when the code changes:

```bash
dotnet watch --project src/Restaurants.API
```

### Sample users

On startup, the API adds sample data to empty tables. All sample users have the password `Password123!` and are for local development only.

| Email | Role |
|---|---|
| `admin@restaurant.com` | Admin |
| `owner@restaurant.com` | Owner |
| `john.doe@hotmail.com` | User |

To call protected endpoints, log in with `POST /api/identity/login` and copy the `accessToken` from the response. Then select **Authorize** in Swagger and paste the token.

## Build

```bash
dotnet restore
dotnet build
```

Release build:

```bash
dotnet build --configuration Release
```

### Clean build

```bash
dotnet clean
dotnet build --no-incremental
```

If old build files still cause problems, for example after changing the .NET version, delete all `bin` and `obj` folders and build again:

```bash
find src tests -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
dotnet build
```

## Tests

The integration tests start their own temporary SQL Server container. Docker must be running, but `docker compose` isn't needed.

```bash
# All tests
dotnet test

# Unit tests only
dotnet test tests/Restaurants.Tests

# Integration tests only
dotnet test tests/Restaurants.IntegrationTests

# One test class
dotnet test tests/Restaurants.Tests --filter "FullyQualifiedName~DateOnlyExtensionsTests"

# With code coverage (saved in each test project's TestResults folder)
dotnet test --collect:"XPlat Code Coverage"
```

## Database migrations

```bash
# Add a migration
dotnet ef migrations add <MigrationName> --project src/Restaurants.Infrastructure --startup-project src/Restaurants.API

# Apply all migrations
dotnet ef database update --project src/Restaurants.Infrastructure --startup-project src/Restaurants.API

# Remove the last migration, if it hasn't been applied
dotnet ef migrations remove --project src/Restaurants.Infrastructure --startup-project src/Restaurants.API
```

## Stop or reset the local services

```bash
# Stop the services and keep the data
docker compose down

# Stop the services and permanently delete all local data
docker compose down --volumes
```

After a reset, start the services and create the database again.

## Troubleshooting

| Problem | Solution |
|---|---|
| Swagger returns 404 | Swagger is only available in the `Development` environment. Use `dotnet run` or a Rider launch profile. |
| The API starts, but there is no data | The API couldn't connect to the database, so it skipped the sample data. Check that SQL Server is running and the database exists (steps 1–3), then restart the API. |
| Integration tests fail immediately | Check that Docker is running. |
| Tests are "Inconclusive" in Rider | Check that the .NET 11 runtime is installed with `dotnet --list-runtimes`. Then restart Rider and rebuild the solution. |

## Continuous integration

GitHub Actions builds the solution and runs the unit and integration tests for every pull request to `main` and every push to `main`. See [ci.yml](.github/workflows/ci.yml).
