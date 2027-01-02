namespace JTL.Module.WorkItem.Application.Queries;

internal interface IWorkItemReadStore
{
    Task<IReadOnlyList<WorkItemDto>> GetByAssigneeIdAsync(Guid assigneeId, CancellationToken ct);
}
