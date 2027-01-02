using FastEndpoints;
using FluentValidation;
using JTL.Module.WorkItem.Application.Queries;
using MediatR;

namespace JTL.Module.WorkItem.Endpoints;

internal sealed class GetWorkItemsByAssigneeIdRequest
{
    public Guid AssigneeId { get; set; }
}

internal sealed class GetWorkItemsByAssigneeIdRequestValidator : Validator<GetWorkItemsByAssigneeIdRequest>
{
    public GetWorkItemsByAssigneeIdRequestValidator()
    {
        RuleFor(x => x.AssigneeId).NotEmpty();
    }
}

internal sealed class WorkItemResponse
{
    public Guid Id { get; set; }

    public Guid AssigneeId { get; set; }

    public string Name { get; set; } = string.Empty;
}

internal sealed class GetWorkItemsByAssigneeIdEndpoint(ISender sender)
    : Endpoint<GetWorkItemsByAssigneeIdRequest, List<WorkItemResponse>>
{
    public override void Configure()
    {
        Get("/work-items");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "List work items by assignee";
            s.Response<List<WorkItemResponse>>(200, "Work items for the assignee");
            s.Response(400, "Invalid assignee id");
        });
    }

    public override async Task HandleAsync(GetWorkItemsByAssigneeIdRequest req, CancellationToken ct)
    {
        var items = await sender.Send(new GetWorkItemByAssigneeIdQuery(req.AssigneeId), ct);
        await SendOkAsync(
            items
                .Select(item => new WorkItemResponse
                {
                    Id = item.Id,
                    AssigneeId = item.AssigneeId,
                    Name = item.Name
                })
                .ToList(),
            ct);
    }
}
