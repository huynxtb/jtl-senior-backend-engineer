using MediatR;

namespace JTL.Module.WorkItem.Application.Queries;

internal sealed record GetWorkItemByAssigneeIdQuery(Guid AssigneeId)
    : IRequest<IReadOnlyList<WorkItemDto>>;

internal sealed class GetWorkItemByAssigneeIdQueryHandler(IWorkItemReadStore workItemReadStore)
    : IRequestHandler<GetWorkItemByAssigneeIdQuery, IReadOnlyList<WorkItemDto>>
{
    public Task<IReadOnlyList<WorkItemDto>> Handle(
        GetWorkItemByAssigneeIdQuery request,
        CancellationToken cancellationToken)
        => workItemReadStore.GetByAssigneeIdAsync(request.AssigneeId, cancellationToken);
}
