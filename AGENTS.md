# AGENTS.md

Project knowledge for coding agents working on this repository.

## What this is

.NET 8 modular monolith for the JTL senior backend take-home. Architecture is Modular Monolith + DDD + CQRS.

Do **not** edit `README.md`.

## Architecture

Two modules, composed by the host:

- **User** (`JTL.Module.User`) — owns user domain, application (commands/queries), endpoints, and persistence. Create and get-by-id are implemented. Domain, application, infrastructure, and endpoints are `internal`; the host only sees `AddUserModule()`. Tests use `InternalsVisibleTo`.
- **WorkItem** (`JTL.Module.WorkItem`) — same internal shape as User. Create and list-by-assignee are implemented. Domain, application, infrastructure, and endpoints are `internal`; the host only sees `AddWorkItemModule()`. Tests use `InternalsVisibleTo`.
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
  JT.Host/                              # wires modules; FastEndpoints host; users.http; work-items.http
  Modules/
    User/
      JTL.Module.User/
        Domain/                         # User entity, UserName value object, IUserRepository
        Application/Commands/           # CreateUserCommand
        Application/Queries/            # GetUserByIdQuery, IUserReadStore, UserDto
        Endpoints/                      # POST /users, GET /users/{id}
        Infrastructure/                 # UserDbContext, UserRepository, UserReadStore, UserContact
      JTL.Module.UserContact/
        Contacts/                       # IUserContact
    WorkItem/
      JTL.Module.WorkItem/
        Domain/                         # WorkItem entity, AssigneeId value object, IWorkItemRepository
        Application/Commands/           # CreateWorkItemCommand
        Application/Queries/            # GetWorkItemByAssigneeIdQuery, IWorkItemReadStore, WorkItemDto
        Endpoints/                      # POST /work-items, GET /work-items?assigneeId
        Infrastructure/                 # WorkItemDbContext, WorkItemRepository, WorkItemReadStore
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
- FastEndpoints.Swagger 5.35.0
- MediatR 12.4.1
- Microsoft.EntityFrameworkCore.InMemory 8.0.11
- xUnit 2.x

Shared MSBuild defaults live in `Directory.Build.props` (`net8.0`, nullable, implicit usings).

## How the host wires modules

`src/JT.Host/Program.cs`:

1. `SwaggerDocument()` then `AddFastEndpoints()` scanning User and WorkItem assemblies
2. `AddMediatR` scanning User and WorkItem assemblies
3. `AddUserModule()` / `AddWorkItemModule()` — register each module's InMemory `DbContext`, write/read stores, and `IUserContact`
4. `UseFastEndpoints().UseSwaggerGen()`

Swagger UI: `http://localhost:5201/swagger`

## User module

- Internals are `internal`. Do not make domain, application, or persistence types public. `AddUserModule()` is the public composition entry.
- Use C# primary constructors for injected types (handlers, stores, endpoints, DbContext). Domain `User` / `UserName` keep private constructors and `Create`.
- `UserName`: required, 5-30 chars, letters and digits only. Equality is case-insensitive; original casing is stored.
- Write side: `IUserRepository.CreateUserAsync` / `ExistsByUserNameAsync` (tracked). Duplicate usernames are rejected because EF InMemory does not enforce unique indexes.
- Read side: `IUserReadStore.GetUserByIdAsync` uses `AsNoTracking`.
- `POST /users` -> `201` `{ id }`; invalid username `400`; duplicate username `409`.
- `GET /users/{id}` -> `200` `{ id, userName }` or `404`.
- Exercise locally with `src/JT.Host/users.http`.

## UserContact

- Public contract: `IUserContact.IsUserExistsAsync(Guid userId, CancellationToken ct)` returns `bool`.
- User module implements it internally with `AsNoTracking` against `UserDbContext` and registers it in `AddUserModule()`.

## WorkItem module

- Internals are `internal`. The only public API is `AddWorkItemModule()`. Tests use `InternalsVisibleTo`.
- Use C# primary constructors for injected types. Domain `WorkItem` / `AssigneeId` keep private constructors and `Create`.
- `AssigneeId`: wraps `Guid`, rejects `Guid.Empty`.
- `Name`: required, trimmed; no extra charset or length rules.
- Write side: `IWorkItemRepository.CreateWorkItemAsync` (tracked). Create checks `IUserContact.IsUserExistsAsync` and throws `UserNotFoundException` when the assignee is missing.
- Read side: `IWorkItemReadStore.GetByAssigneeIdAsync` uses `AsNoTracking`. Unknown assignees return an empty list.
- `POST /work-items` with `{ name, assigneeId }` -> `201` `{ id }`; invalid fields `400`; missing assignee `404`.
- `GET /work-items?assigneeId={id}` -> `200` `[{ id, assigneeId, name }]`.
- Exercise locally with `src/JT.Host/work-items.http`.

## Out of scope (do not add unless a later spec says so)

- Authentication / authorization
- Observability, structured logging pipelines, metrics
- Production database providers
- Command/query abstraction refactor (`ICommand` / `IQuery`)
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

- `JTL.Module.User.Tests` covers `UserName`, `User.Create`, `CreateUserCommand`, `GetUserByIdQuery`, and `IUserContact`.
- `JTL.Module.UserContact.Tests` covers the public `IUserContact` surface.
- `JTL.Module.WorkItem.Tests` covers `AssigneeId`, `WorkItem.Create`, `CreateWorkItemCommand`, and `GetWorkItemByAssigneeIdQuery`.

## Plans

- Setup: `ai-journey/plans/01-architecture-and-project-setup.md`
- User module: `ai-journey/plans/02-user-module.md`
- Work item module: `ai-journey/plans/03-work-item-module.md`
