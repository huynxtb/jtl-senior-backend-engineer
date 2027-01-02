using JTL.Module.User.Domain;
using UserEntity = JTL.Module.User.Domain.User;

namespace JTL.Module.User.Tests.Domain;

public class UserTests
{
    [Fact]
    public void Create_SetsIdAndUserName()
    {
        var userName = UserName.Create("alice1");

        var user = UserEntity.Create(userName);

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(userName, user.UserName);
        Assert.Equal("alice1", user.UserName.Value);
    }
}
