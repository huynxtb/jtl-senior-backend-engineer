using JTL.Module.UserContact.Contacts;

namespace JTL.Module.UserContact.Tests;

public class IUserContactTests
{
    [Fact]
    public void IsUserExistsAsync_IsThePublicSurface()
    {
        var method = typeof(IUserContact).GetMethod(nameof(IUserContact.IsUserExistsAsync));

        Assert.NotNull(method);
        Assert.True(method.IsPublic);
        Assert.Equal(typeof(Task<bool>), method.ReturnType);
        Assert.Collection(
            method.GetParameters(),
            parameter =>
            {
                Assert.Equal("userId", parameter.Name);
                Assert.Equal(typeof(Guid), parameter.ParameterType);
            },
            parameter =>
            {
                Assert.Equal("ct", parameter.Name);
                Assert.Equal(typeof(CancellationToken), parameter.ParameterType);
            });
    }
}
