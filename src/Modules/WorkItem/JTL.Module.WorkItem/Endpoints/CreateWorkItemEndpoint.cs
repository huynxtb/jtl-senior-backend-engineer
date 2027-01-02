using FastEndpoints;
using FluentValidation;
using JTL.Module.WorkItem.Application;
using JTL.Module.WorkItem.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace JTL.Module.WorkItem.Endpoints;

internal sealed class CreateWorkItemRequest
{
    public string Name { get; set; } = string.Empty;

    public Guid AssigneeId { get; set; }
}

internal sealed class CreateWorkItemRequestValidator : Validator<CreateWorkItemRequest>
{
    public CreateWorkItemRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.AssigneeId).NotEmpty();
    }
}

internal sealed class CreateWorkItemResponse
{
    public Guid Id { get; set; }
}

internal sealed class CreateWorkItemEndpoint(ISender sender)
    : Endpoint<CreateWorkItemRequest, CreateWorkItemResponse>
{
    public override void Configure()
    {
        Post("/work-items");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create a work item for an assignee";
            s.ExampleRequest = new CreateWorkItemRequest
            {
                Name = "Fix login",
                AssigneeId = Guid.Parse("00000000-0000-0000-0000-000000000001")
            };
            s.Response<CreateWorkItemResponse>(201, "Work item created");
            s.Response(400, "Invalid work item");
            s.Response(404, "Assignee not found");
        });
    }

    public override async Task HandleAsync(CreateWorkItemRequest req, CancellationToken ct)
    {
        try
        {
            var id = await sender.Send(new CreateWorkItemCommand(req.Name, req.AssigneeId), ct);
            await SendAsync(new CreateWorkItemResponse { Id = id }, StatusCodes.Status201Created, ct);
        }
        catch (InvalidWorkItemNameException ex)
        {
            AddError(r => r.Name, ex.Message);
            await SendErrorsAsync(StatusCodes.Status400BadRequest, ct);
        }
        catch (InvalidAssigneeIdException ex)
        {
            AddError(r => r.AssigneeId, ex.Message);
            await SendErrorsAsync(StatusCodes.Status400BadRequest, ct);
        }
        catch (UserNotFoundException)
        {
            await SendNotFoundAsync(ct);
        }
    }
}
