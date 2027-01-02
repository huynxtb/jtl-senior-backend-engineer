# Work Item Module Implementation

## Scope

Implement [specs/03.work item module.md](../specs/03.work%20item%20module.md) in `JTL.Module.UserContact` and `JTL.Module.WorkItem`. Mirror the User module structure already documented in [AGENTS.md](../../AGENTS.md) and [plans/02-user-module.md](02-user-module.md). Do not edit [README.md](../../README.md). Leave [specs/03.command query abstraction.md](../specs/03.command%20query%20abstraction.md) out of this change; commands and queries stay on MediatR `IRequest`.

The spec leaves several details unnamed. This plan uses the choices confirmed for this work:

- `IUserContact.IsUserExistsAsync(Guid userId, CancellationToken ct)` returns `bool`. `false` means the user is missing.
- `POST /work-items` with `{ "name": "...", "assigneeId": "..." }` -> `201` `{ "id": "..." }`
- `GET /work-items?assigneeId={id}` -> `200` `[{ "id": "...", "assigneeId": "...", "name": "..." }]`
- Missing assignee on create -> `404`
- Missing required fields or empty `AssigneeId` -> `400`
- Work item `Name`: required, non-whitespace after trim. No extra charset or length rules.
- `AssigneeId` value object wraps `Guid` and rejects `Guid.Empty`.
- GET does not check user existence; unknown assignees return an empty list.
- Visibility: WorkItem internals stay `internal`. The public APIs are `AddWorkItemModule()` and `IUserContact`. Tests use `InternalsVisibleTo`.

## Current state

User create/get already works. [JTL.Module.UserContact](../../src/Modules/User/JTL.Module.UserContact) is contracts-only with an empty [Contacts](../../src/Modules/User/JTL.Module.UserContact/Contacts) folder. [WorkItemDbContext](../../src/Modules/WorkItem/JTL.Module.WorkItem/Infrastructure/WorkItemDbContext.cs) has no entities. [WorkItemModuleRegistration.cs](../../src/Modules/WorkItem/JTL.Module.WorkItem/WorkItemModuleRegistration.cs) only registers InMemory EF. WorkItem and UserContact tests are placeholders. Host already scans both module assemblies and calls `AddUserModule()` / `AddWorkItemModule()`.

## Module boundary

```mermaid
flowchart LR
  Client[HTTP client]
  CreateEp[CreateWorkItemEndpoint]
  GetEp[GetWorkItemsByAssigneeIdEndpoint]
  MediatR[MediatR]
  CreateCmd[CreateWorkItemCommand]
  GetQ[GetWorkItemByAssigneeIdQuery]
  Contact[IUserContact]
  UserDb[UserDbContext InMemory]
  Repo[IWorkItemRepository]
  ReadStore[IWorkItemReadStore]
  WorkDb[WorkItemDbContext InMemory]

  Client --> CreateEp --> MediatR --> CreateCmd
  CreateCmd --> Contact --> UserDb
  CreateCmd --> Repo --> WorkDb
  Client --> GetEp --> MediatR --> GetQ --> ReadStore --> WorkDb
```

`JTL.Module.WorkItem` continues to reference only `JTL.Module.UserContact`. Never add a WorkItem -> User project reference. `IUserContact` lives in UserContact; the User module implements and registers it.

## UserContact

Add public [Contacts/IUserContact.cs](../../src/Modules/User/JTL.Module.UserContact/Contacts/IUserContact.cs):

```csharp
public interface IUserContact
{
    Task<bool> IsUserExistsAsync(Guid userId, CancellationToken ct);
}
```

Implement it in the User module as an internal `UserContact` that queries `UserDbContext.Users` with `AsNoTracking`. Register `IUserContact` in [UserModuleRegistration.cs](../../src/Modules/User/JTL.Module.User/UserModuleRegistration.cs). Remove `Contacts/.gitkeep`.

## WorkItem domain

Add under [src/Modules/WorkItem/JTL.Module.WorkItem/Domain](../../src/Modules/WorkItem/JTL.Module.WorkItem/Domain):

- `AssigneeId` value object: private ctor, `Create(Guid)`, equality, `Value`. Reject `Guid.Empty`.
- `WorkItem` entity: `Guid Id`, `AssigneeId AssigneeId`, `string Name`, all `private set`, private ctor, `static WorkItem Create(AssigneeId assigneeId, string name)` that assigns a new `Guid`. Name is required and trimmed.
- `IWorkItemRepository.CreateWorkItemAsync(WorkItem workItem, CancellationToken ct)` write side.

Use C# primary constructors for injected types. Domain types keep private constructors and `Create` factories, matching User.

## Application

- [Application/Commands](../../src/Modules/WorkItem/JTL.Module.WorkItem/Application/Commands): `CreateWorkItemCommand(string Name, Guid AssigneeId)` returns `Guid`. Handler builds `AssigneeId`, calls `IUserContact.IsUserExistsAsync`, throws `UserNotFoundException` when false, then `WorkItem.Create` and persist.
- [Application/Queries](../../src/Modules/WorkItem/JTL.Module.WorkItem/Application/Queries): `IWorkItemReadStore.GetByAssigneeIdAsync`, `GetWorkItemByAssigneeIdQuery(Guid AssigneeId)` returns `IReadOnlyList<WorkItemDto>` (`Guid Id`, `Guid AssigneeId`, `string Name`).
- Application exceptions: `UserNotFoundException`, plus invalid name / invalid assignee id so endpoints can map `400`.

## Infrastructure

Update [WorkItemDbContext](../../src/Modules/WorkItem/JTL.Module.WorkItem/Infrastructure/WorkItemDbContext.cs): `DbSet<WorkItem>`, EF mapping, `AssigneeId` conversion to `Guid`. Make the context `internal` and switch it to a primary constructor, matching `UserDbContext`.

- `WorkItemRepository` implements `IWorkItemRepository` (tracked writes).
- `WorkItemReadStore` implements `IWorkItemReadStore` with `AsNoTracking`.

Register both stores in [WorkItemModuleRegistration.cs](../../src/Modules/WorkItem/JTL.Module.WorkItem/WorkItemModuleRegistration.cs). Grant `InternalsVisibleTo` for `JTL.Module.WorkItem.Tests` in [JTL.Module.WorkItem.csproj](../../src/Modules/WorkItem/JTL.Module.WorkItem/JTL.Module.WorkItem.csproj).

## Endpoints and local exercise

Under [Endpoints](../../src/Modules/WorkItem/JTL.Module.WorkItem/Endpoints):

- `CreateWorkItemRequest` with FluentValidation for required `Name` and `AssigneeId`. Thin FastEndpoint sends the command. Map `UserNotFoundException` to `404`, invalid name/assignee to `400`. `201` body is `{ id }`.
- GET endpoint binds `assigneeId` from the query string, sends `GetWorkItemByAssigneeIdQuery`, returns the dto list.

`AllowAnonymous`. Declare `Produces` / `Summary` so Swagger lists `201`, `200`, `400`, and `404`.

Add [src/JT.Host/work-items.http](../../src/JT.Host/work-items.http) covering create success, list by assignee, missing user `404`, and missing required fields `400`. Keep [users.http](../../src/JT.Host/users.http) as the user setup step.

## Tests

Replace placeholders:

- [JTL.Module.WorkItem.Tests](../../tests/Modules/WorkItem/JTL.Module.WorkItem.Tests): `AssigneeId`, `WorkItem.Create`, `CreateWorkItemCommand` success and missing user, `GetWorkItemByAssigneeIdQuery` returns matching items.
- [JTL.Module.User.Tests](../../tests/Modules/User/JTL.Module.User.Tests): `IUserContact.IsUserExistsAsync` true/false against InMemory `UserDbContext`. Add a UserContact project reference if the test uses the public interface.
- [JTL.Module.UserContact.Tests](../../tests/Modules/User/JTL.Module.UserContact.Tests): keep a contract-level fact that `IUserContact` is the public surface.

## Docs and verification

- Save this plan to `ai-journey/plans/03-work-item-module.md`
- Update [AGENTS.md](../../AGENTS.md): UserContact and WorkItem are implemented; out-of-scope no longer lists WorkItem/UserContact; document routes, `IUserContact`, and `work-items.http`
- `dotnet build`, `dotnet test`
- Run the host and exercise create user, create work item, list by assignee, missing user `404`, missing fields `400`

## Out of scope

- Command/query abstraction refactor
- Auth, production DB, README edits
