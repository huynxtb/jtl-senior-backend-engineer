namespace JTL.Module.WorkItem.Application.Queries;

internal sealed record WorkItemDto(Guid Id, Guid AssigneeId, string Name);
