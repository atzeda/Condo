# Solution structure

## Current mode
- One solution
- One API host
- Modular monolith
- Future split into services remains possible

## First implementation slice
Property module:
- Building
- PropertyUnit
- CRUD + tests
- Temporary in-memory persistence already present for flow wiring
- Replace with EF Core/PostgreSQL in the next step
