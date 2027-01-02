using JTL.Module.User.Domain;
using JTL.Module.User.Infrastructure;
using JTL.Module.UserContact.Contacts;
using Microsoft.EntityFrameworkCore;
using UserContactImpl = JTL.Module.User.Infrastructure.UserContact;
using UserEntity = JTL.Module.User.Domain.User;

namespace JTL.Module.User.Tests.Infrastructure;

public class UserContactTests
{
    [Fact]
    public async Task IsUserExistsAsync_ReturnsTrueWhenUserExists()
    {
        await using var db = CreateDbContext();
        var user = UserEntity.Create(UserName.Create("alice1"));
        db.Users.Add(user);
        await db.SaveChangesAsync();
        IUserContact contact = new UserContactImpl(db);

        var exists = await contact.IsUserExistsAsync(user.Id, CancellationToken.None);

        Assert.True(exists);
    }

    [Fact]
    public async Task IsUserExistsAsync_ReturnsFalseWhenUserIsMissing()
    {
        await using var db = CreateDbContext();
        IUserContact contact = new UserContactImpl(db);

        var exists = await contact.IsUserExistsAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(exists);
    }

    private static UserDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<UserDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new UserDbContext(options);
    }
}
