# Architecture and Project Setup

## Scope

Follow [specs/01.architecture & project setup.md](../../specs/01.architecture%20&%20project%20setup.md): create the solution, projects, folders, and package references only. No User/WorkItem business logic, endpoints, or persistence models.

Constraints from the spec:
- Do not edit [README.md](../../README.md)
- After the scaffold, add [AGENTS.md](../../AGENTS.md)
- Save this plan under `ai-journey/plans/`

Folder spelling: use `WorkItem` (spec `WorrkItem` treated as a typo). Keep `JT.Host` as written.

## Target layout

```
JTL.sln
global.json                          # pin SDK 8.0.x
Directory.Build.props                # net8.0, nullable, implicit usings
src/
  JT.Host/
  Modules/
    User/
      JTL.Module.User/
        Domain/
        Application/Commands/
        Application/Queries/
        Endpoints/
        Infrastructure/
      JTL.Module.UserContact/
        Contacts/
    WorkItem/
      JTL.Module.WorkItem/           # same folders as User
tests/
  Modules/
    User/
      JTL.Module.User.Tests/
      JTL.Module.UserContact.Tests/
    WorkItem/
      JTL.Module.WorkItem.Tests/
ai-journey/plans/
AGENTS.md
```

Empty folders get `.gitkeep` so the DDD/CQRS shape is in git.

## Project graph

```mermaid
flowchart LR
  Host[JT.Host]
  User[JTL.Module.User]
  UserContact[JTL.Module.UserContact]
  WorkItem[JTL.Module.WorkItem]
  UserTests[JTL.Module.User.Tests]
  ContactTests[JTL.Module.UserContact.Tests]
  WorkItemTests[JTL.Module.WorkItem.Tests]

  Host --> User
  Host --> WorkItem
  User --> UserContact
  WorkItem --> UserContact
  UserTests --> User
  ContactTests --> UserContact
  WorkItemTests --> WorkItem
```

- `JT.Host`: ASP.NET Core web host. References both modules. Registers FastEndpoints, MediatR, and EF Core InMemory. No auth, logging pipeline, or observability.
- `JTL.Module.User` / `JTL.Module.WorkItem`: class libraries with FastEndpoints, MediatR, and `Microsoft.EntityFrameworkCore.InMemory`.
- `JTL.Module.UserContact`: contracts-only library. No FastEndpoints/EF unless needed later.
- `JTL.Module.WorkItem` references `JTL.Module.UserContact` only (not User internals).
- `JTL.Module.User` also references `JTL.Module.UserContact` so the User module can implement the public contract later.
- Test projects: xUnit + `Microsoft.NET.Test.Sdk` + `xunit.runner.visualstudio`. One empty placeholder fact per project so `dotnet test` runs.

## Library setup, no logic

- Target `net8.0` even though the machine default SDK is 10.x. `global.json` pins `8.0.428`.
- Package lines compatible with .NET 8: FastEndpoints 5.x, MediatR 12.x, EF Core InMemory 8.x, xUnit 2.x.
- Host `Program.cs` only: `WebApplication.CreateBuilder`, FastEndpoints, MediatR assembly scan, InMemory EF registration placeholders, `app.UseFastEndpoints()`, `app.Run()`.
- Module projects: empty registration extension methods (`AddUserModule` / `AddWorkItemModule`) with no handlers, entities, or endpoints.
- No sample CRUD, no Swagger unless required for the host to start.

## Verification

- `dotnet restore` / `dotnet build` / `dotnet test` succeed on .NET 8
- Host starts (`dotnet run --project src/JT.Host`)

## Docs after scaffold

- Copy the approved plan to `ai-journey/plans/`
- Write [AGENTS.md](../../AGENTS.md): architecture, project map, module boundary (`WorkItem` -> `UserContact` only), stack, commands, and out-of-scope items (no auth, logging, observability, README edits)
