using JTL.Module.UserContact.Contacts;
using JTL.Module.WorkItem.Application;
using JTL.Module.WorkItem.Application.Commands;
using JTL.Module.WorkItem.Domain;
using WorkItemEntity = JTL.Module.WorkItem.Domain.WorkItem;

namespace JTL.Module.WorkItem.Tests.Application;

public class CreateWorkItemCommandTests
{
    [Fact]
    public async Task Handle_ReturnsNewId()
    {
        var assigneeId = Guid.NewGuid();
        var repository = new FakeWorkItemRepository();
        var handler = new CreateWorkItemCommandHandler(
            repository,
            new FakeUserContact(assigneeId));

        var id = await handler.Handle(
            new CreateWorkItemCommand("Fix login", assigneeId),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, id);
        Assert.Single(repository.WorkItems);
        Assert.Equal(id, repository.WorkItems[0].Id);
        Assert.Equal(assigneeId, repository.WorkItems[0].AssigneeId.Value);
        Assert.Equal("Fix login", repository.WorkItems[0].Name);
    }

    [Fact]
    public async Task Handle_RejectsMissingUser()
    {
        var assigneeId = Guid.NewGuid();
        var repository = new FakeWorkItemRepository();
        var handler = new CreateWorkItemCommandHandler(
            repository,
            new FakeUserContact());

        var ex = await Assert.ThrowsAsync<UserNotFoundException>(
            () => handler.Handle(
                new CreateWorkItemCommand("Fix login", assigneeId),
                CancellationToken.None));

        Assert.Equal(assigneeId, ex.UserId);
        Assert.Empty(repository.WorkItems);
    }

    [Fact]
    public async Task Handle_RejectsEmptyAssigneeId()
    {
        var handler = new CreateWorkItemCommandHandler(
            new FakeWorkItemRepository(),
            new FakeUserContact());

        await Assert.ThrowsAsync<InvalidAssigneeIdException>(
            () => handler.Handle(
                new CreateWorkItemCommand("Fix login", Guid.Empty),
                CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsInvalidName()
    {
        var assigneeId = Guid.NewGuid();
        var handler = new CreateWorkItemCommandHandler(
            new FakeWorkItemRepository(),
            new FakeUserContact(assigneeId));

        await Assert.ThrowsAsync<InvalidWorkItemNameException>(
            () => handler.Handle(
                new CreateWorkItemCommand("   ", assigneeId),
                CancellationToken.None));
    }

    private sealed class FakeWorkItemRepository : IWorkItemRepository
    {
        public List<WorkItemEntity> WorkItems { get; } = [];

        public Task CreateWorkItemAsync(WorkItemEntity workItem, CancellationToken ct)
        {
            WorkItems.Add(workItem);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUserContact(params Guid[] existingUserIds) : IUserContact
    {
        public Task<bool> IsUserExistsAsync(Guid userId, CancellationToken ct)
            => Task.FromResult(existingUserIds.Contains(userId));
    }
}
