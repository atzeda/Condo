# Local Development Setup

This document explains how to clone the CondoHub backend, configure it, and run it locally (including using Docker).  It is intended for a developer who is setting up the project on a new machine.

---

## Prerequisites

1. **Operating System**: Windows 10/11, macOS or Linux (instructions mainly use PowerShell/Unix shell).  Adjust commands accordingly.
2. **Git** installed and available on `PATH`.
3. **.NET SDK 8.0** (or the version specified in `Directory.Build.props`) – download from https://dotnet.microsoft.com.
4. **Docker Desktop** with containers and compose support enabled.
5. (Optional) **Visual Studio 2022/2023** or **VS Code** for editing, debugging, and running the solution.
6. **PostgreSQL client** (`psql`) if you plan to connect outside of Docker.

---

## PowerShell Quick Start

Assuming all prerequisites are installed, the following linear PowerShell sequence will clone the repo and bring the backend online with Docker:

```powershell
# 0. set working folder where you want the repo
cd C:\Dev\Projects

# 1. clone and navigate
git clone https://github.com/<your-org>/CondosHub.git
cd CondosHub\Backend

# 2. build solution to restore packages
dotnet build

# 3. start supporting services via Docker
docker-compose up -d --build

# 4. verify containers
docker ps

# 5. connect to postgres to ensure it’s ready
docker exec -it condo-postgres psql -U condo -d condo -c "SELECT 1;"

# 6. create identity migration (one‑time)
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

The application will be listening on `http://localhost:5000` (see `appsettings.Development.json` for overrides).  To stop and clean everything:

```powershell
# when finished
cd ..\..\..\
docker-compose down -v
```
```

---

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

* `docker-compose.yml` – describes containers used by the system (Postgres, Redis, etc.).
* `src/Api/Condo.Api/appsettings.Development.json` – local configuration for the API.

Read them to understand connection strings, ports, and other settings you may need to match.

---

## Building the Solution

From the `Backend` directory run:

```sh
dotnet build
```

This will restore packages and compile every project.  Warnings are okay, errors must be fixed before proceeding.

### Running the API locally (no Docker)

```sh
cd src/Api/Condo.Api
dotnet run
```

The API listens on `http://localhost:5000` (or whatever is set in `appsettings.json`).

---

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

   ```sh
# identity schema

dotnet ef migrations add InitialIdentitySchema \
    --project src/Modules/Identity/Condo.Modules.Identity.Persistence \
    --startup-project src/Api/Condo.Api

# update property database

dotnet ef database update \
    --project src/Modules/Property/Condo.Modules.Property.Persistence \
    --startup-project src/Api/Condo.Api

# update identity database explicitly by context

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
docker-compose down
```

   Use `docker-compose down -v` to also remove volumes (data will be lost).

---

The above steps ensure you have a working Docker-based environment; the same commands work on another PC once the repo is cloned and prerequisites installed.
---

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
curl -X POST http://localhost:5000/api/v1/properties \
  -H "Content-Type: application/json" \
  -d '{"buildingId":"00000000-0000-0000-0000-000000000000","name":"Main St"}'

# list units for a property
curl http://localhost:5000/api/v1/properties/00000000-0000-0000-0000-000000000000/units

# create a payment (Finance module)
curl -X POST http://localhost:5000/api/v1/units/00000000-0000-0000-0000-000000000000/payments \
  -H "Content-Type: application/json" \
  -d '{"buildingId":"00000000-0000-0000-0000-000000000000","unitId":"00000000-0000-0000-0000-000000000000","amount":100.00}'
```

Replace GUID placeholders with actual values returned by the system when creating resources.

You can copy the payloads directly into Swagger "Try it out" windows as well.

---

## Additional tooling

* **dotnet-ef** – the Entity Framework CLI is required to run migrations (`dotnet tool install --global dotnet-ef`).
* **Postman/HTTPie** – to exercise endpoints.
* **PgAdmin**, **DBeaver**, or another PostgreSQL GUI/SQL client if you prefer visual database inspection or multi‑database support.

---

## Troubleshooting

* If `dotnet ef` complains about missing projects, ensure you are running from the `Backend` folder and the solution has been built.
* For EF Core errors about connection strings, check `appsettings.Development.json` and the `docker-compose` network.
* If Docker containers fail to start, run `docker-compose down` then `docker-compose up --build` to rebuild.

---

By following these steps, a new developer can clone, configure, build and run CondoHub on their local PC with or without Docker.  Keep the YAML and JSON files handy for reference as they describe the environment details.