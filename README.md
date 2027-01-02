## Architecture

Clean Architecture: The layout looks like Clean Architecture, with folders `Domain`, `Application`, `Infrastructure`, and `Endpoints`.

Module boundaries: User and Work Item do not reference each other. Work Item only talks to `JTL.Module.UserContact` through `IUserContact`.

CQRS flow: FastEndpoints is HTTP only. An endpoint binds the request, injects `ISender` (MediatR), and calls `Handle`. Handlers return the result. Endpoints map that to HTTP.

DDD: `User` and `WorkItem` are created through factories and cannot be edited from outside.

## Trade-offs

- I registered services by hand. With few repos, services this is easy to follow. Later the setup methods will get long, so auto-registration would help. I skipped that for now because the project is still small.
- I kept the layers as folders, not as separate projects. The split is not strict yet, but later I can move each folder into its own project without rewriting the features. I chose this because it looks clean, is easy to maintain, and keeps each layer clear. If I later split the app further, this layout is easier to change.
- I used MediatR because I already know it. FastEndpoints has a command bus, but it has no matching query type, which can be confusing. MediatR is a bit extra at this size. On a larger project it helps with logging, shared steps around handlers, and adding new features.

## With more time

- Put each layer in its own project
- Register services automatically with Scrutor
- Use a Bloom filter to check if a username already exists
- Add `ICommand`, `IQuery`, `ICommandHandler`, and `IQueryHandler` instead of `IRequest` and `IRequestHandler`
- Group endpoints
- Add shared validation for commands with FluentValidation, plus one place to handle errors
- Use AutoMapper or Mapster instead of mapping by hand
