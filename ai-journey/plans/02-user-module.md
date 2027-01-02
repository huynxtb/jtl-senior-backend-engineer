# User Module Implementation

## Scope

Implement [specs/02.user module.md](../../specs/02.user%20module.md) inside `JTL.Module.User`. Leave WorkItem and UserContact unchanged. Do not edit [README.md](../../README.md). Also add Swagger UI and a `.http` file so the User endpoints can be exercised locally.

The spec does not name HTTP routes or the exact username charset. This plan uses:

- `POST /users` with `{ "userName": "..." }` -> `201` `{ "id": "..." }`
- `GET /users/{id}` -> `200` `{ "id": "...", "userName": "..." }` or `404`
- Invalid username -> `400`
- Duplicate username -> `409` (the only status the spec names)
- Username: required, 5-30 chars, letters and digits only (rejects `@`, `#`, `$`, spaces, and other symbols)
- Uniqueness: case-insensitive; store the original casing
- Visibility: module types are `internal` so internals do not leak. The only public API is `AddUserModule()`. Tests use `InternalsVisibleTo`.

## Current state

The solution is a scaffold only. [UserDbContext.cs](../../src/Modules/User/JTL.Module.User/Infrastructure/UserDbContext.cs) has no entities. [UserModuleRegistration.cs](../../src/Modules/User/JTL.Module.User/UserModuleRegistration.cs) only registers InMemory EF. [HostScaffoldEndpoint.cs](../../src/JT.Host/HostScaffoldEndpoint.cs) exists so FastEndpoints can start with zero real endpoints.

## Request flow

```mermaid
flowchart LR
  Client[HTTP client]
  CreateEp[CreateUserEndpoint]
  GetEp[GetUserByIdEndpoint]
  MediatR[MediatR]
  CreateCmd[CreateUserCommand]
  GetQ[GetUserByIdQuery]
  Repo[IUserRepository]
  ReadStore[IUserReadStore]
  Db[UserDbContext InMemory]

  Client --> CreateEp --> MediatR --> CreateCmd --> Repo --> Db
  Client --> GetEp --> MediatR --> GetQ --> ReadStore --> Db
```

Write path uses tracking and `SaveChanges`. Read path uses `AsNoTracking` and projects to `UserDto`.

## Visibility

Spec note: use `internal` so the module does not leak internals.

- Public: `UserModuleRegistration.AddUserModule()` — host composition only
- Internal: domain, application (commands/queries/exceptions), infrastructure, and FastEndpoints types
- [JTL.Module.User.csproj](../../src/Modules/User/JTL.Module.User/JTL.Module.User.csproj) grants `InternalsVisibleTo` for `JTL.Module.User.Tests`

WorkItem still cannot reference User internals; it goes through `JTL.Module.UserContact` when that contract exists.

Injected types (handlers, repositories, read store, endpoints, `UserDbContext`) use C# primary constructors. Domain `User` / `UserName` keep private constructors and `Create` factories.

## Domain

Add under [src/Modules/User/JTL.Module.User/Domain](../../src/Modules/User/JTL.Module.User/Domain):

- `UserName` value object: private ctor, `Create(string)`, equality, `Value`. Enforce required, length 5-30, letters/digits only.
- `User` entity: `Guid Id`, `UserName UserName`, both `private set`, private ctor, `static User Create(UserName userName)` that assigns a new `Guid`.
- `IUserRepository` write side:
  - `CreateUserAsync(User user, CancellationToken ct)` as specified
  - `ExistsByUserNameAsync(UserName userName, CancellationToken ct)` so the command can check duplicates. EF InMemory does not enforce unique indexes, so this lookup is required.

Remove `Domain/.gitkeep` once real files exist.

## Application

- [Application/Commands](../../src/Modules/User/JTL.Module.User/Application/Commands): `CreateUserCommand(string UserName)` returns `Guid`. Handler builds `UserName`, rejects duplicates, calls `User.Create`, persists, returns the new id.
- [Application/Queries](../../src/Modules/User/JTL.Module.User/Application/Queries): `IUserReadStore.GetUserByIdAsync`, `GetUserByIdQuery(Guid Id)` returns `UserDto?` (`Guid Id`, `string UserName`).
- Small application exceptions for duplicate username and invalid username so endpoints can map status codes.

## Infrastructure

Update [UserDbContext](../../src/Modules/User/JTL.Module.User/Infrastructure/UserDbContext.cs): `DbSet<User>`, EF mapping for `User` and `UserName` conversion, max length 30.

- `UserRepository` implements `IUserRepository` (tracked writes).
- `UserReadStore` implements `IUserReadStore` with `AsNoTracking`.

Register both in `AddUserModule()`.

## Endpoints and host

Under [Endpoints](../../src/Modules/User/JTL.Module.User/Endpoints): request/response types plus thin FastEndpoints that send MediatR commands/queries. `AllowAnonymous` (no auth in this take-home). Each endpoint declares `Produces` / `Summary` so Swagger lists `201`, `200`, `400`, `404`, and `409`.

Host changes:

- Point FastEndpoints discovery at the User and WorkItem assemblies so module endpoints are found.
- Delete [HostScaffoldEndpoint.cs](../../src/JT.Host/HostScaffoldEndpoint.cs) once User endpoints exist.
- Add `FastEndpoints.Swagger` 5.35.0 to [JT.Host.csproj](../../src/JT.Host/JT.Host.csproj). In [Program.cs](../../src/JT.Host/Program.cs), call `SwaggerDocument()` before `AddFastEndpoints()`, then `UseFastEndpoints().UseSwaggerGen()`. Swagger UI is at `http://localhost:5201/swagger`.

## Local API exercise

Add [src/JT.Host/users.http](../../src/JT.Host/users.http) with `@host = http://localhost:5201` and requests for:

- `POST /users` success (`201`)
- `GET /users/{id}` success (`200`)
- duplicate username (`409`)
- invalid username (`400`)
- missing id (`404`)

## Tests

Replace the placeholder in [JTL.Module.User.Tests](../../tests/Modules/User/JTL.Module.User.Tests):

- `UserName` rejects empty, short, long, and special characters; accepts a valid name
- `User.Create` sets id and username
- `CreateUserCommand` returns an id and rejects a duplicate username
- `GetUserByIdQuery` returns the dto or null

Keep UserContact and WorkItem placeholder tests.

## Docs and verification

- Save this plan to `ai-journey/plans/02-user-module.md`
- Update [AGENTS.md](../../AGENTS.md): User module is implemented; scaffold endpoint is gone; Swagger and `users.http` are available; WorkItem still has no business logic
- `dotnet build`, `dotnet test`
- Run the host, open Swagger UI, and run [users.http](../../src/JT.Host/users.http) for create, get, duplicate `409`, invalid username `400`, missing id `404`

## Out of scope

- WorkItem APIs and UserContact contracts
- Auth, production DB, README edits
