# AGENTS.md

Project knowledge for coding agents working on this repository.

## What this is

.NET 8 modular monolith for the JTL senior backend take-home. Architecture is Modular Monolith + DDD + CQRS. This pass is **codebase and library setup only**: no User/WorkItem business logic yet.

Do **not** edit `README.md`.

## Architecture

Two modules, composed by the host:

- **User** (`JTL.Module.User`) — owns user domain, application (commands/queries), endpoints, and persistence.
- **WorkItem** (`JTL.Module.WorkItem`) — same internal shape as User.
- **UserContact** (`JTL.Module.UserContact`) — public contracts only. WorkItem must not reference User internals.

```
JT.Host
  -> JTL.Module.User       -> JTL.Module.UserContact
  -> JTL.Module.WorkItem   -> JTL.Module.UserContact
```

Module boundary rule: `JTL.Module.WorkItem` references `JTL.Module.UserContact` only. Never add a project reference from WorkItem to `JTL.Module.User`.

## Layout

```
src/
  JT.Host/                              # wires modules; FastEndpoints host
  Modules/
    User/
      JTL.Module.User/
        Domain/                         # entities, value objects, enums
        Application/Commands/
        Application/Queries/
        Endpoints/                      # requests, responses, FastEndpoints
        Infrastructure/                 # persistence, external services
      JTL.Module.UserContact/
        Contacts/                       # cross-module contracts
    WorkItem/
      JTL.Module.WorkItem/              # same folders as User
tests/
  Modules/
    User/
      JTL.Module.User.Tests/
      JTL.Module.UserContact.Tests/
    WorkItem/
      JTL.Module.WorkItem.Tests/
```

Folder name is `WorkItem` (spec typo `WorrkItem` was corrected). Host project name is `JT.Host` as specified.

## Stack

- .NET 8 (`global.json` pins SDK `8.0.428`, `rollForward: latestFeature`)
- FastEndpoints 5.35.0
- MediatR 12.4.1
- Microsoft.EntityFrameworkCore.InMemory 8.0.11
- xUnit 2.x

Shared MSBuild defaults live in `Directory.Build.props` (`net8.0`, nullable, implicit usings).

## How the host wires modules

`src/JT.Host/Program.cs`:

1. `AddFastEndpoints()`
2. `AddMediatR` scanning User and WorkItem assemblies
3. `AddUserModule()` / `AddWorkItemModule()` — register each module's InMemory `DbContext`
4. `UseFastEndpoints()`

Empty `DbContext` types live in each module's `Infrastructure/` folder. They have no entities/DbSets yet.

FastEndpoints 5.x throws if it discovers zero endpoints. `JT.Host/HostScaffoldEndpoint.cs` (`GET /_scaffold`) exists only so the host can start. Remove it when real module endpoints exist.

## Out of scope (do not add unless a later spec says so)

- Authentication / authorization
- Observability, structured logging pipelines, metrics
- Swagger/OpenAPI
- Production database providers
- Business logic, domain models, real commands/queries/endpoints
- Edits to `README.md`

## Commands

```
dotnet restore
dotnet build
dotnet test
dotnet run --project src/JT.Host
```

Host default URL: `http://localhost:5201` (`src/JT.Host/Properties/launchSettings.json`).

## Tests

Each test project has one placeholder fact so `dotnet test` is green. Replace those with real tests when module logic is added. Test projects already reference their production projects.

## Plans

Approved setup plan: `ai-journey/plans/01-architecture-and-project-setup.md`.
