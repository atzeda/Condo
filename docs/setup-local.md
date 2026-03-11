# Local Development Setup

This document explains how to run the backend in its current split-service form from the monorepo.

## Current State

The backend now has two runtime shapes:

- `Condo.Api`: the transitional single-host API that still wires all modules together.
- Independent service hosts under `apps/backend/src/Services`:
  - `PropertyService`
  - `IdentityService`
  - `ExpenseAllocationService`
  - `LedgerService`
  - `BillingOrchestrationService`

The repository is still a monorepo. Shared code stays under `BuildingBlocks`, module code stays under `Modules`, and each deployable service has its own API host under `Services`.

Important: the split-service runtime now uses gRPC for all internal service-to-service calls. Public client access remains HTTP/REST on the `510x` ports, while internal gRPC traffic uses the `610x` ports.

## Prerequisites

1. .NET SDK `9.0.x`
2. Docker Desktop with Compose
3. `dotnet-ef`
4. `curl`
5. `jq` for the verification flow below

Install EF CLI once if needed:

```sh
dotnet tool install --global dotnet-ef
```

## Repository Layout

Relevant paths:

- `apps/backend/Condo.sln`
- `apps/backend/src/Api/Condo.Api`
- `apps/backend/src/Services/Property/Condo.Services.Property.Api`
- `apps/backend/src/Services/Identity/Condo.Services.Identity.Api`
- `apps/backend/src/Services/ExpenseAllocation/Condo.Services.ExpenseAllocation.Api`
- `apps/backend/src/Services/Ledger/Condo.Services.Ledger.Api`
- `apps/backend/src/Services/BillingOrchestration/Condo.Services.BillingOrchestration.Api`
- `apps/backend/src/Modules/*`
- `apps/backend/deploy/k8s/*`

## Start Shared Infrastructure

From the repository root:

If you already have an older local Postgres volume from before the split-service migration work, reset it once first so the migration history matches the current repo:

```sh
docker compose down -v --remove-orphans
```

Then start the shared infrastructure:

```sh
docker compose up -d
```

Expected local infrastructure ports:

- Postgres: `localhost:5432`
- Redis: `localhost:6379`
- Kafka: `localhost:9092`
- PgAdmin: `localhost:5051`

Quick checks:

```sh
docker compose ps
nc -z localhost 5432
nc -z localhost 6379
nc -z localhost 9092
```

## Restore And Build

From the repository root:

```sh
dotnet restore apps/backend/Condo.sln
dotnet build apps/backend/Condo.sln
```

If you only want to build the split services:

```sh
dotnet build apps/backend/src/Services/Property/Condo.Services.Property.Api/Condo.Services.Property.Api.csproj
dotnet build apps/backend/src/Services/Identity/Condo.Services.Identity.Api/Condo.Services.Identity.Api.csproj
dotnet build apps/backend/src/Services/ExpenseAllocation/Condo.Services.ExpenseAllocation.Api/Condo.Services.ExpenseAllocation.Api.csproj
dotnet build apps/backend/src/Services/Ledger/Condo.Services.Ledger.Api/Condo.Services.Ledger.Api.csproj
dotnet build apps/backend/src/Services/BillingOrchestration/Condo.Services.BillingOrchestration.Api/Condo.Services.BillingOrchestration.Api.csproj
```

## Database Migrations

Migration files are now present for:

- Property
- Identity
- ExpenseAllocation
- Ledger

Apply all schemas:

```sh
dotnet ef database update \
  --project apps/backend/src/Modules/Property/Condo.Modules.Property.Persistence \
  --startup-project apps/backend/src/Services/Property/Condo.Services.Property.Api

dotnet ef database update \
  --context IdentityDbContext \
  --project apps/backend/src/Modules/Identity/Condo.Modules.Identity.Persistence \
  --startup-project apps/backend/src/Services/Identity/Condo.Services.Identity.Api

dotnet ef database update \
  --context ExpenseAllocationDbContext \
  --project apps/backend/src/Modules/ExpenseAllocation/Condo.Modules.ExpenseAllocation.Persistence \
  --startup-project apps/backend/src/Services/ExpenseAllocation/Condo.Services.ExpenseAllocation.Api

dotnet ef database update \
  --context FinanceDbContext \
  --project apps/backend/src/Modules/Finance/Condo.Modules.Finance.Persistence \
  --startup-project apps/backend/src/Services/Ledger/Condo.Services.Ledger.Api
```

All modules currently point at the same physical Postgres database by default, but each one owns its own schema:

- `property`
- `identity`
- `expense_allocation`
- `ledger`

If any migration fails because a local schema already exists with mismatched history, reset the Docker volume and rerun the migration commands:

```sh
docker compose down -v --remove-orphans
docker compose up -d
```

## Run The Split Services

Run each service in its own terminal from the repository root.

Each service now listens on two ports:

- HTTP/REST: `5101` to `5105`
- gRPC: `6101` to `6105`

You do not need `ASPNETCORE_URLS` for local development anymore because the split hosts bind their HTTP and gRPC ports from `ServiceEndpoints` in `appsettings.json`.

### Terminal 1: PropertyService

```sh
ASPNETCORE_ENVIRONMENT=Development \
dotnet run --project apps/backend/src/Services/Property/Condo.Services.Property.Api/Condo.Services.Property.Api.csproj
```

### Terminal 2: IdentityService

```sh
ASPNETCORE_ENVIRONMENT=Development \
dotnet run --project apps/backend/src/Services/Identity/Condo.Services.Identity.Api/Condo.Services.Identity.Api.csproj
```

### Terminal 3: ExpenseAllocationService

```sh
ASPNETCORE_ENVIRONMENT=Development \
dotnet run --project apps/backend/src/Services/ExpenseAllocation/Condo.Services.ExpenseAllocation.Api/Condo.Services.ExpenseAllocation.Api.csproj
```

### Terminal 4: LedgerService

```sh
ASPNETCORE_ENVIRONMENT=Development \
dotnet run --project apps/backend/src/Services/Ledger/Condo.Services.Ledger.Api/Condo.Services.Ledger.Api.csproj
```

### Terminal 5: BillingOrchestrationService

```sh
ASPNETCORE_ENVIRONMENT=Development \
dotnet run --project apps/backend/src/Services/BillingOrchestration/Condo.Services.BillingOrchestration.Api/Condo.Services.BillingOrchestration.Api.csproj
```

Default downstream gRPC URLs are already set in the split-service `appsettings.json` files:

- ExpenseAllocation -> Property: `http://localhost:6101`
- Ledger -> ExpenseAllocation: `http://localhost:6103`
- Ledger -> Identity: `http://localhost:6102`
- BillingOrchestration -> ExpenseAllocation: `http://localhost:6103`
- BillingOrchestration -> Ledger: `http://localhost:6104`

If you need to override ports locally, use configuration overrides such as:

```sh
ServiceEndpoints__HttpPort=5201 ServiceEndpoints__GrpcPort=6201 dotnet run --project ...
```

## Development Authentication

The local service hosts use the built-in `DevBearer` authentication handler from `Condo.BuildingBlocks.Authentication`.

That handler authenticates every request as an admin user in development, so you can call the protected HTTP endpoints directly with `curl` during local testing. You do not need to mint or pass a JWT for the flows below.

## Health Checks

Verify each host:

```sh
curl http://localhost:5101/health
curl http://localhost:5102/health
curl http://localhost:5103/health
curl http://localhost:5104/health
curl http://localhost:5105/health
```

Optional root checks:

```sh
curl http://localhost:5101/
curl http://localhost:5102/
curl http://localhost:5103/
curl http://localhost:5104/
curl http://localhost:5105/
```

Optional internal port checks:

```sh
nc -z localhost 6101
nc -z localhost 6102
nc -z localhost 6103
nc -z localhost 6104
nc -z localhost 6105
```

## Communication Verification

The flow below exercises service-to-service communication across the split hosts.

### 1. Create a building in PropertyService

```sh
BUILDING_ID=$(
  curl -s -X POST http://localhost:5101/api/v1/buildings \
    -H "Content-Type: application/json" \
    -d '{"name":"Demo Building","buildingCode":"DEMO-001","addressLine":"Athens"}' \
  | jq -r '.'
)
echo "$BUILDING_ID"
```

### 2. Create two units in PropertyService

```sh
UNIT_A_ID=$(
  curl -s -X POST http://localhost:5101/api/v1/buildings/$BUILDING_ID/units \
    -H "Content-Type: application/json" \
    -d '{"unitNumber":"A1","type":"Apartment","ownershipShare":60,"isClosed":false}' \
  | jq -r '.'
)

UNIT_B_ID=$(
  curl -s -X POST http://localhost:5101/api/v1/buildings/$BUILDING_ID/units \
    -H "Content-Type: application/json" \
    -d '{"unitNumber":"B1","type":"Apartment","ownershipShare":40,"isClosed":false}' \
  | jq -r '.'
)
```

### 3. Assign a tenant in IdentityService

```sh
curl -s -X POST http://localhost:5102/api/v1/units/$UNIT_A_ID/assign-tenant \
  -H "Content-Type: application/json" \
  -d '{"userId":"00000000-0000-0000-0000-000000000123"}'
```

### 4. Create an expense in ExpenseAllocationService

```sh
EXPENSE_ID=$(
  curl -s -X POST http://localhost:5103/api/v1/buildings/$BUILDING_ID/expenses \
    -H "Content-Type: application/json" \
    -d '{"title":"Water bill","amount":100.00,"category":"Utilities"}' \
  | jq -r '.id'
)
echo "$EXPENSE_ID"
```

### 5. Check ExpenseAllocationService can query PropertyService

```sh
curl http://localhost:5103/api/v1/buildings/$BUILDING_ID/expenses/preview-allocation \
  -X POST \
  -H "Content-Type: application/json" \
  -d '{"amount":100.00}'
```

### 6. Run the full billing workflow through BillingOrchestrationService

This triggers:

- BillingOrchestration -> ExpenseAllocation finalize allocation
- BillingOrchestration -> Ledger generate liabilities
- Ledger -> ExpenseAllocation expense/allocation reads
- Ledger -> Identity assignment reads

```sh
curl -s -X POST \
  http://localhost:5105/api/v1/buildings/$BUILDING_ID/expenses/$EXPENSE_ID/run-billing-workflow \
  | jq
```

### 7. Verify liabilities and ledger entries in LedgerService

```sh
curl -s http://localhost:5104/api/v1/buildings/$BUILDING_ID/liabilities | jq
curl -s http://localhost:5104/api/v1/units/$UNIT_A_ID/liabilities | jq
curl -s http://localhost:5104/api/v1/units/$UNIT_A_ID/ledger | jq
```

### 8. Register a payment in LedgerService

```sh
curl -s -X POST http://localhost:5104/api/v1/units/$UNIT_A_ID/payments \
  -H "Content-Type: application/json" \
  -d "{\"buildingId\":\"$BUILDING_ID\",\"amount\":60.00,\"note\":\"Paid in full\"}" \
  | jq
```

### 9. Verify the liability closed and the payment ledger entry was added

```sh
curl -s http://localhost:5104/api/v1/units/$UNIT_A_ID/liabilities | jq
curl -s http://localhost:5104/api/v1/units/$UNIT_A_ID/ledger | jq
```

If these calls succeed, the split hosts are up, the gRPC service-to-service communication path is working, and the local create -> allocate -> bill -> pay flow is healthy end to end.

## Transitional Monolith

You can still run the old combined host:

```sh
ASPNETCORE_ENVIRONMENT=Development \
ASPNETCORE_URLS=http://localhost:52212 \
dotnet run --project apps/backend/src/Api/Condo.Api/Condo.Api.csproj
```

Use this only if you explicitly want the transitional all-in-one host. For local microservice validation, use the five split services instead.

## Tests

Architecture tests:

```sh
dotnet test apps/backend/tests/Condo.Architecture.Tests/Condo.Architecture.Tests.csproj
```

Property unit tests:

```sh
dotnet test apps/backend/tests/Condo.Modules.Property.Tests.Unit/Condo.Modules.Property.Tests.Unit.csproj
```

The legacy API integration tests still target `Condo.Api`. They are not a substitute for validating the split-service runtime.

## Stop Everything

Stop the running `dotnet run` processes in their terminals, then stop shared infrastructure:

```sh
docker compose down --remove-orphans
```

To remove Postgres data as well:

```sh
docker compose down -v
```

## Troubleshooting

### `docker compose` cannot reach Docker

Make sure Docker Desktop is running and your shell can access the Docker socket.

### `dotnet ef database update` fails because tables already exist

Your local Docker Postgres volume is probably carrying an older schema or migration history. Reset it and re-run the migrations:

```sh
docker compose down -v --remove-orphans
docker compose up -d
```

### Split services start but workflow calls fail

Check these service dependencies first:

- `ExpenseAllocationService` needs `PropertyService`
- `LedgerService` needs `ExpenseAllocationService` and `IdentityService`
- `BillingOrchestrationService` needs `ExpenseAllocationService` and `LedgerService`

Check both port sets:

- public HTTP ports `5101` to `5105`
- internal gRPC ports `6101` to `6105`

### Swagger

Each service exposes Swagger in development:

- `http://localhost:5101/swagger`
- `http://localhost:5102/swagger`
- `http://localhost:5103/swagger`
- `http://localhost:5104/swagger`
- `http://localhost:5105/swagger`

### Current transport note

The service contracts under `apps/backend/src/Contracts/Grpc` are now active runtime contracts. Internal service-to-service communication uses gRPC on the `610x` ports, while external and manual development flows still use HTTP/REST on the `510x` ports.
