using JTL.Module.WorkItem.Application.Queries;
using Microsoft.EntityFrameworkCore;

namespace JTL.Module.WorkItem.Infrastructure;

internal sealed class WorkItemReadStore(WorkItemDbContext workItemDbContext) : IWorkItemReadStore
{
    public async Task<IReadOnlyList<WorkItemDto>> GetByAssigneeIdAsync(Guid assigneeId, CancellationToken ct)
    {
        var items = await workItemDbContext.WorkItems
            .AsNoTracking()
            .Where(item => item.AssigneeId.Value == assigneeId)
            .ToListAsync(ct);

        return items
            .Select(item => new WorkItemDto(item.Id, item.AssigneeId.Value, item.Name))
            .ToList();
    }
}
