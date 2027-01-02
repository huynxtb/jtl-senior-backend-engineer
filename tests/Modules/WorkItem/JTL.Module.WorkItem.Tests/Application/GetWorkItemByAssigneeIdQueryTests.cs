using JTL.Module.WorkItem.Application.Queries;

namespace JTL.Module.WorkItem.Tests.Application;

public class GetWorkItemByAssigneeIdQueryTests
{
    [Fact]
    public async Task Handle_ReturnsMatchingItems()
    {
        var assigneeId = Guid.NewGuid();
        var otherAssigneeId = Guid.NewGuid();
        var store = new FakeWorkItemReadStore();
        store.Items.Add(new WorkItemDto(Guid.NewGuid(), assigneeId, "Fix login"));
        store.Items.Add(new WorkItemDto(Guid.NewGuid(), otherAssigneeId, "Other"));
        store.Items.Add(new WorkItemDto(Guid.NewGuid(), assigneeId, "Write tests"));
        var handler = new GetWorkItemByAssigneeIdQueryHandler(store);

        var result = await handler.Handle(
            new GetWorkItemByAssigneeIdQuery(assigneeId),
            CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.Equal(assigneeId, item.AssigneeId));
        Assert.Contains(result, item => item.Name == "Fix login");
        Assert.Contains(result, item => item.Name == "Write tests");
    }

    [Fact]
    public async Task Handle_ReturnsEmptyWhenNoneMatch()
    {
        var handler = new GetWorkItemByAssigneeIdQueryHandler(new FakeWorkItemReadStore());

        var result = await handler.Handle(
            new GetWorkItemByAssigneeIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        Assert.Empty(result);
    }

    private sealed class FakeWorkItemReadStore : IWorkItemReadStore
    {
        public List<WorkItemDto> Items { get; } = [];

        public Task<IReadOnlyList<WorkItemDto>> GetByAssigneeIdAsync(Guid assigneeId, CancellationToken ct)
            => Task.FromResult<IReadOnlyList<WorkItemDto>>(
                Items.Where(item => item.AssigneeId == assigneeId).ToList());
    }
}
