# Judgment

## Where AI helped

- Suggested Central Package Manager. I had missed that, so I kept it.
- Its create HostScaffoldEndpoint to avoid exception from FastEndpoints at the spec `ai-journey\specs\01.architecture & project setup.md` - That point I dont know at that time
- Its auto write a test - good
- Aslo its choose the record type, sealed class very well
- It suggest to create the swagger on spec 2 - I had missed that
- Write the API description 

## Where it was wrong or unhelpful

- On `01.architecture & project setup.md` it wrote empty feature files like `CreateUserEndpoint.cs` with `throw NotImplementedException`. That spec I just ask to create the skeleton.
- In `ExistsByUserNameAsync` method its use `userDbContext.Users.ToListAsync(ct)` and then use in-memory filter to check exists
- It does not create the validation in Endpoints 
- It does not use Group in the Endpoint - Its fine for now but if the project grow I will ask to use Group Endpoint 

## Where I overrode it

- In `ExistsByUserNameAsync` I ask the AI remove use in-memeory filter to use database query instead
- Ask AI to add validation to Endpoint and just keep the validation logic simple