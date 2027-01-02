using JTL.Module.User.Application;
using JTL.Module.User.Application.Commands;
using JTL.Module.User.Domain;
using UserEntity = JTL.Module.User.Domain.User;

namespace JTL.Module.User.Tests.Application;

public class CreateUserCommandTests
{
    [Fact]
    public async Task Handle_ReturnsNewId()
    {
        var repository = new FakeUserRepository();
        var handler = new CreateUserCommandHandler(repository);

        var id = await handler.Handle(new CreateUserCommand("alice1"), CancellationToken.None);

        Assert.NotEqual(Guid.Empty, id);
        Assert.Single(repository.Users);
        Assert.Equal(id, repository.Users[0].Id);
        Assert.Equal("alice1", repository.Users[0].UserName.Value);
    }

    [Fact]
    public async Task Handle_RejectsDuplicateUserName()
    {
        var repository = new FakeUserRepository();
        var handler = new CreateUserCommandHandler(repository);
        await handler.Handle(new CreateUserCommand("alice1"), CancellationToken.None);

        var ex = await Assert.ThrowsAsync<DuplicateUserNameException>(
            () => handler.Handle(new CreateUserCommand("ALICE1"), CancellationToken.None));

        Assert.Equal("ALICE1", ex.UserName);
        Assert.Single(repository.Users);
    }

    [Fact]
    public async Task Handle_RejectsInvalidUserName()
    {
        var handler = new CreateUserCommandHandler(new FakeUserRepository());

        await Assert.ThrowsAsync<InvalidUserNameException>(
            () => handler.Handle(new CreateUserCommand("ab@#"), CancellationToken.None));
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public List<UserEntity> Users { get; } = [];

        public Task CreateUserAsync(UserEntity user, CancellationToken ct)
        {
            Users.Add(user);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsByUserNameAsync(UserName userName, CancellationToken ct)
            => Task.FromResult(Users.Any(user => user.UserName.Equals(userName)));
    }
}
