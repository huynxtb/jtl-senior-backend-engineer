using JTL.Module.User.Application.Queries;

namespace JTL.Module.User.Tests.Application;

public class GetUserByIdQueryTests
{
    [Fact]
    public async Task Handle_ReturnsDtoWhenFound()
    {
        var id = Guid.NewGuid();
        var store = new FakeUserReadStore();
        store.Users[id] = new UserDto(id, "alice1");
        var handler = new GetUserByIdQueryHandler(store);

        var result = await handler.Handle(new GetUserByIdQuery(id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("alice1", result.UserName);
    }

    [Fact]
    public async Task Handle_ReturnsNullWhenMissing()
    {
        var handler = new GetUserByIdQueryHandler(new FakeUserReadStore());

        var result = await handler.Handle(new GetUserByIdQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.Null(result);
    }

    private sealed class FakeUserReadStore : IUserReadStore
    {
        public Dictionary<Guid, UserDto> Users { get; } = [];

        public Task<UserDto?> GetUserByIdAsync(Guid id, CancellationToken ct)
            => Task.FromResult(Users.TryGetValue(id, out var user) ? user : null);
    }
}
