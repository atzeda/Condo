# Condo Backend Fixed Skeleton

This is a minimal build-first skeleton:
- Condo.Api
- BuildingBlocks (Domain/Application/Authentication/Infrastructure)
- Property module (Domain/Contracts/Application/Persistence/Infrastructure)

Notes:
- Persistence is intentionally in-memory in this first pass.
- `PropertyDbContext` is only a placeholder for the next EF Core step and is not used by the running app yet.
- Development auth uses a dev authentication scheme with seeded claims.
