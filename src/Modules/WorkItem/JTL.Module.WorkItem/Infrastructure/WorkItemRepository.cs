using JTL.Module.WorkItem.Domain;
using WorkItemEntity = JTL.Module.WorkItem.Domain.WorkItem;

namespace JTL.Module.WorkItem.Infrastructure;

internal sealed class WorkItemRepository(WorkItemDbContext workItemDbContext) : IWorkItemRepository
{
    public async Task CreateWorkItemAsync(WorkItemEntity workItem, CancellationToken ct)
    {
        workItemDbContext.WorkItems.Add(workItem);
        await workItemDbContext.SaveChangesAsync(ct);
    }
}
