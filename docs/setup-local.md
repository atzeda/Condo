# Local Development Setup

This document explains how to clone the CondoHub backend, configure it, and run it locally (including using Docker).  It is intended for a developer who is setting up the project on a new machine.

## Architecture Justification

The project is a **modular monolith** (monolith with modules) that follows **Clean Architecture** and **Domain-Driven Design (DDD)** principles, designed for future transition to microservices. It doesn't have the classic layered architecture (Presentation → Service → Repository → DB) because this can lead to "anemic domain models" where business logic leaks into services instead of staying in the Domain.

### Why This Structure (Instead of Classic Service/Repo Layers)
- **Domain Layer**: Contains entities, value objects, domain events, and business rules. It's the core, without dependencies on external layers (e.g., DB, APIs).
- **Application Layer**: Handles use cases via commands/queries and handlers. Defines interfaces for external dependencies (repos, messaging), but doesn't implement them.
- **Infrastructure Layer**: Controllers, messaging adapters, external integrations. Depends on Application.
- **Persistence Layer**: EF Core repos that implement the interfaces of the Application. Depends on Domain and Application.

This is **CQRS-ready** (commands for writes, queries for reads) and **event-driven**, with an outbox pattern for asynchronous communication. Each module (Property, Finance, etc.) can become a separate service in the future.

### Why Monorepo But With This Structure?
It's a monorepo to share shared building blocks (e.g., Domain, Application abstractions), but modules are isolated. The structure supports the event-driven architecture with Kafka:

- **Use Case**: Kafka as backbone for asynchronous communication between microservices. Domain events (e.g., expense creation, payment registration) are published and consumed for coordination and eventual consistency.
- **Patterns**: Event-driven architecture, Publish/Subscribe, asynchronous integration, event replay for recovery.
- **Robustness**: High availability with partition replication, ordered delivery, data retention.

The project is built for scalability: modules can split into services, with Kafka connecting the events. The classic layered architecture wouldn't fit this distributed, event-based model—it would make transition harder and leak business logic. Instead, this structure keeps the Domain pure and layers loosely coupled, ready for microservices.

## Repository Structure (Monorepo)

This is a **monorepo** containing multiple apps and shared resources:

```
CondosHub/
├── apps/
│   ├── backend/          ← C# .NET backend (Condo.sln)
│   │   ├── src/          (Application layers, modules)
│   │   ├── tests/        (Unit, integration tests)
│   │   ├── docs/
│   │   ├── Condo.sln
│   │   └── docker-compose.yml (shared services)
│   └── web/              ← Frontend (React/Vue/etc)
│       ├── src/
│       ├── public/
│       └── package.json
├── docs/                 ← Repository-level documentation
├── docker-compose.yml    ← Shared database, cache, messaging infra
├── README.md
└── .gitignore
```

- **Backend** lives in `apps/backend/` with its own `.sln` and independent structure.
- **Frontend** lives in `apps/web/` with its own build setup.
- **Docker Compose** at repo root orchestrates shared services (Postgres, Redis, Kafka) for  entire monorepo.
- **Docs** at repo root cover the whole project; backend-specific setup is in this file.

### Tools

1. **Operating System**: Windows 10/11, macOS or Linux (instructions mainly use PowerShell/Unix shell).  Adjust commands accordingly.
2. **Git** installed and available on `PATH`.
3. **.NET SDK 9.0** (or the version specified in `Directory.Build.props`) – download from https://dotnet.microsoft.com.
4. **Docker Desktop** with containers and compose support enabled.
5. (Optional) **Visual Studio 2022/2023** or **VS Code** for editing, debugging, and running the solution.
6. **PostgreSQL client** (`psql`) if you plan to connect outside of Docker.

## PowerShell Quick Start

Assuming all prerequisites are installed, the following linear PowerShell sequence will clone the repo and bring the backend online with Docker:

```powershell
# 0. set working folder where you want the repo
cd C:\Dev\Projects

# 1. clone and navigate to backend
git clone https://github.com/<your-org>/CondosHub.git
cd CondosHub\apps\backend

# 2. build solution to restore packages
dotnet build

# 3. start supporting services via Docker (from monorepo root)
cd ..\..
docker-compose up -d --build

# 4. verify containers
docker ps

# 5. connect to postgres to ensure it's ready
docker exec -it condo-postgres psql -U condo -d condo -c "SELECT 1;"

# 6. navigate back to backend
cd apps\backend

# 7. create identity migration (one‑time)
dotnet ef migrations add InitialIdentitySchema \
    --project src/Modules/Identity/Condo.Modules.Identity.Persistence \
    --startup-project src/Api/Condo.Api

# 7. apply database updates

dotnet ef database update \
    --project src/Modules/Property/Condo.Modules.Property.Persistence \
    --startup-project src/Api/Condo.Api

dotnet ef database update \
    --context IdentityDbContext \
    --project src/Modules/Identity/Condo.Modules.Identity.Persistence \
    --startup-project src/Api/Condo.Api

# 8. run the API locally (using containerized DB/Redis)
cd src\Api\Condo.Api
dotnet run
```

The application will be listening on `http://localhost:52212/swagger/index.html` (see `appsettings.Development.json` for overrides).  To stop and clean everything:

```powershell
# when finished
cd ..\..\..\..\
docker-compose down -v
```

## Repository Checkout

```sh
cd <your-workspace>
# clone the repo
git clone https://github.com/<your-org>/CondosHub.git
cd CondosHub/Backend
```

The solution file (`Condo.sln`) lives in `Backend/` and contains all the projects.

### Inspect configuration

Several of the YAML files in the repo configure the development environment:

* `docker-compose.yml` at **monorepo root** – describes containers used by the system (Postgres, Redis, Kafka, Zookeeper).
* `apps/backend/src/Api/Condo.Api/appsettings.Development.json` – local backend API configuration.

Read them to understand connection strings, ports, and other settings you may need to match.


## Building the Solution

From the `apps/backend` directory run:

```powershell
dotnet build
```

This will restore packages and compile every project.  Warnings are okay, errors must be fixed before proceeding.

### Running the API locally (no Docker)

```powershell
cd src/Api/Condo.Api
dotnet run
```

The API listens on `http://localhost:52212` (or whatever is set in `appsettings.Development.json`).

## Docker-based Development

The repository includes a `docker-compose.yml` at the root which defines the local services used by the application.  By default it starts:

* `condo-postgres` – PostgreSQL 15 database with `condo` user/DB
* `condo-redis` – Redis instance used for caching / messaging

You can examine the compose file to see port mappings, volume mounts and any environment variables used by the containers.

1. **Start the environment**:

   ```sh
   docker-compose up -d
   ```

   If you modify Dockerfiles or the compose configuration run `docker-compose up -d --build` to rebuild the images.

2. **Check container status**:

   ```sh
   docker ps
   ```

   Look for `condo-postgres` and `condo-redis` in the output.

3. **Access the database from the host**:

   ```sh
   docker exec -it condo-postgres psql -U condo -d condo
   ```

   A `psql` prompt indicates connectivity; `\q` quits.  You can also connect with any client (e.g. DBeaver) using `localhost:5432` and credentials from the compose file.

4. **Applying EF Core migrations** – the database must be running first.
   
   #### Identity schema
      ```sh
      dotnet ef migrations add InitialIdentitySchema \
         --project src/Modules/Identity/Condo.Modules.Identity.Persistence \
         --startup-project src/Api/Condo.Api
      ```

   #### Update property database

   ```sh
   dotnet ef database update \
      --project src/Modules/Property/Condo.Modules.Property.Persistence \
      --startup-project src/Api/Condo.Api
   ```

   #### Update identity database explicitly by context

   ```sh
   dotnet ef database update \
      --context IdentityDbContext \
      --project src/Modules/Identity/Condo.Modules.Identity.Persistence \
      --startup-project src/Api/Condo.Api
   ```

   Migrations are stored in the persistence projects; they target the `condo` database by default via connection strings in `appsettings.Development.json`.

5. **Run the API inside/outside Docker**:

   If you prefer to run the API in a container, the compose file includes a service for the API (you can add one if missing).  Otherwise, run locally:

   ```sh
   cd src/Api/Condo.Api
   dotnet run
   ```

   The app will connect to the Dockerized Postgres and Redis using network aliases defined in compose.

6. **Stopping / cleaning up**:

   ```sh
   docker-compose down --remove-orphans
   ```

   Use `docker-compose down -v` to also remove volumes (data will be lost).


*Note: The above steps ensure you have a working Docker-based environment; the same commands work on another PC once the repo is cloned and prerequisites installed.*

## Environment Variables and Configuration

* You can override settings by setting environment variables or editing the JSON config files.
* The `docker-compose.yml` file exposes ports; change them if they conflict with other services.

## Using Swagger / Sample Requests

The API exposes OpenAPI/Swagger UI when running in development mode at `http://localhost:52212/swagger/index.html` (port may vary; check the console output when you start the API).

### Interactive exploration

1. Open a browser and navigate to `/swagger`.
2. Click on an endpoint to expand it and use the "Try it out" button.
3. Provide sample JSON in the request body and hit "Execute" to see the response.

### Common sample payloads

Below are a few example `curl` commands you can run against the local server.  Adjust `localhost:5000` and resource ids as needed.

```sh
# register a new property
curl -X POST http://localhost:52212/api/v1/properties \
  -H "Content-Type: application/json" \
  -d '{"buildingId":"00000000-0000-0000-0000-000000000000","name":"Main St"}'

# list units for a property
curl http://localhost:52212/api/v1/properties/00000000-0000-0000-0000-000000000000/units

# create a payment (Finance module)
curl -X POST http://localhost:52212/api/v1/units/00000000-0000-0000-0000-000000000000/payments \
  -H "Content-Type: application/json" \
  -d '{"buildingId":"00000000-0000-0000-0000-000000000000","unitId":"00000000-0000-0000-0000-000000000000","amount":100.00}'
```

Replace GUID placeholders with actual values returned by the system when creating resources.

You can copy the payloads directly into Swagger "Try it out" windows as well.

## Running Tests

The backend includes unit and integration tests using **xUnit**. Run them from `apps/backend/`:

### Unit Tests

All unit tests run without Docker services:

```powershell
# Run all unit tests
dotnet test

# Run specific test project
dotnet test tests/Condo.Modules.Property.Tests.Unit/Condo.Modules.Property.Tests.Unit.csproj

# Run with verbose output
dotnet test -v normal

# Generate code coverage report
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

Test output example (successful):
```
[xUnit.net] Discovered: Condo.Modules.Property.Tests.Unit
[xUnit.net] Starting: Condo.Modules.Property.Tests.Unit
[xUnit.net] Finished: Condo.Modules.Property.Tests.Unit
  Passed Condo.Modules.Property.Tests.Unit.BuildingTests.Create_building_should_set_initial_state [1 s]
Passed: 1   Failed: 0   Error(s): 0
```

### Integration Tests

Integration tests require Docker services (Postgres, Redis) to be running. They test the full API with real database:

```powershell
# 1. Start Docker services from monorepo root
cd C:\Users\ArisTzedakis\source\repos\CondosHub
docker-compose up -d

# 2. Apply migrations (if not already done)
cd apps\backend
dotnet ef database update \
    --project src/Modules/Property/Condo.Modules.Property.Persistence \
    --startup-project src/Api/Condo.Api

# 3. Run integration tests
dotnet test tests/Condo.Api.Tests.Integration/Condo.Api.Tests.Integration.csproj

# Or from the integration test directory:
cd tests\Condo.Api.Tests.Integration
dotnet test
```

### Test Structure

- **Unit Tests**: `tests/Condo.Modules.*.Tests.Unit/` – test domain logic, application handlers, and business rules in isolation (no external dependencies).
  - Example: `tests/Condo.Modules.Property.Tests.Unit/BuildingTests.cs`
  - Run: `dotnet test` (all) or target specific project

- **Integration Tests**: `tests/Condo.Api.Tests.Integration/` – test full API endpoints with real database and cached services.
  - Requires Docker services running
  - Tests hit real Postgres database at `localhost:5432`
  - Tests use Redis cache at `localhost:6379`
  - Run: `dotnet test` after docker-compose up

### Troubleshooting Tests

| Issue | Solution |
|-------|----------|
| Tests not discovered | Ensure `[Fact]` attribute decorates test methods; check csproj for xunit package references |
| Integration tests fail to connect | Run `docker-compose up -d` from monorepo root; verify `docker ps` shows `condo-postgres` and `condo-redis` |
| Database schema errors | Apply migrations: `dotnet ef database update --project <persistence-project>` |
| Port conflicts | Edit `docker-compose.yml` to use different ports; update `appsettings.Development.json` connection strings accordingly |

* **dotnet-ef** – the Entity Framework CLI is required to run migrations (`dotnet tool install --global dotnet-ef`).
* **Postman/HTTPie** – to exercise endpoints.
* **PgAdmin**, **DBeaver**, or another PostgreSQL GUI/SQL client if you prefer visual database inspection or multi‑database support.

## Troubleshooting

* If `dotnet ef` complains about missing projects, ensure you are running from the `Backend` folder and the solution has been built.
* For EF Core errors about connection strings, check `appsettings.Development.json` and the `docker-compose` network.
* If Docker containers fail to start, run `docker-compose down` then `docker-compose up --build` to rebuild.

---

By following these steps, a new developer can clone, configure, build and run CondoHub on their local PC with or without Docker.  Keep the YAML and JSON files handy for reference as they describe the environment details.