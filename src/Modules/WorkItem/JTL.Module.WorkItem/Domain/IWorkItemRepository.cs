namespace JTL.Module.WorkItem.Domain;

internal interface IWorkItemRepository
{
    Task CreateWorkItemAsync(WorkItem workItem, CancellationToken ct);
}
