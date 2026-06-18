# OptiCare.Api

A small ASP.NET Core (C# / .NET 8) REST API for an ophthalmic care portal: patient
records plus an optometric **prescription transposer**. This is my first .NET
service, a deliberate port of patterns from my TypeScript and Python projects
(`transposerx`, `KitTracker`, `auris`) onto the Microsoft stack.

It follows the architecture from the freeCodeCamp article *"How to Build
Microservices-Based REST APIs for Healthcare Portals"* (ASP.NET, EF Core,
resource-oriented REST, proper status codes), mapped onto a domain I already know.

## What it does

| Endpoint | Method | Purpose |
|---|---|---|
| `/api/patients` | GET | List all patients |
| `/api/patients/{id}` | GET | Get one patient (404 if missing) |
| `/api/patients` | POST | Create a patient (400 on invalid input) |
| `/api/patients/{id}` | PUT | Update a patient |
| `/api/patients/{id}` | DELETE | Delete a patient |
| `/api/transpositions` | POST | Transpose a sphere/cylinder/axis prescription |
| `/health` | GET | Health check |

## Run it

```bash
# from the repo root
dotnet run --project OptiCare.Api
# then open http://localhost:5121/swagger
```

Quick smoke test:

```bash
curl http://localhost:5121/api/patients
curl -X POST http://localhost:5121/api/transpositions \
  -H "Content-Type: application/json" \
  -d '{"sphere":-2.00,"cylinder":-1.50,"axis":90}'
# -> {"sphere":-3.5,"cylinder":1.5,"axis":180}
```

## Test it

```bash
dotnet test
```

Nine tests, two layers:

- **Unit tests** (`TranspositionServiceTests`) exercise the pure transposition
  math in isolation: no web host, no database.
- **Integration tests** (`PatientsApiTests`) boot the real ASP.NET Core pipeline
  in memory with `WebApplicationFactory` and hit the HTTP endpoints end to end,
  including the 400-validation and 404-not-found paths. This is the C# analogue
  of the Playwright / Supertest API tests in my TypeScript projects.

## Design notes (the "why")

- **Thin controllers, injected services.** The transposition math lives behind
  `ITranspositionService` and is registered in the DI container, so the
  controller stays thin and the logic is unit-testable on its own. Same instinct
  as the shared `@transposerx/utils` package in my TS monorepo.
- **EF Core `DbContext` ≈ Prisma.** `PatientDbContext` plays the role Prisma plays
  in my Node apps: a typed gateway to the store. I used the in-memory provider so
  the demo runs with zero infrastructure; switching to SQL Server or Postgres is a
  one-line change in `Program.cs`.
- **Database-per-service.** Per the microservices article, this context owns only
  the `Patients` table; no cross-service coupling.
- **Validation at the edge.** `[ApiController]` + data-annotation attributes mean
  invalid input returns `400` automatically before any business logic runs.
- **The transposition formula.** `newSphere = sphere + cylinder`,
  `newCylinder = -cylinder`, `newAxis = (axis + 90)` wrapped into `1..180`.
  A property test confirms applying it twice returns the original prescription.

## How this maps to my existing work

| This .NET project | My existing project | Shared pattern |
|---|---|---|
| `ITranspositionService` (DI, unit-tested) | `@transposerx/utils` shared package | Pure logic isolated from transport |
| `PatientDbContext` (EF Core) | Prisma ORM in `auris` / `KitTracker` | Typed data access layer |
| `WebApplicationFactory` tests | Playwright / Supertest E2E | Real pipeline, in-memory, isolated |
| Data-annotation validation → 400 | Zod / server-side validation | Reject bad input at the boundary |

> First .NET project, built to make the move from TypeScript/Python to the
> Microsoft stack concrete rather than aspirational.
