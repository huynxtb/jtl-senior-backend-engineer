using JTL.Module.User.Domain;

namespace JTL.Module.User.Tests.Domain;

public class UserNameTests
{
    [Fact]
    public void Create_AcceptsValidName()
    {
        var userName = UserName.Create("alice");

        Assert.Equal("alice", userName.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsMissingName(string? value)
    {
        var ex = Assert.Throws<ArgumentException>(() => UserName.Create(value));

        Assert.Equal("value", ex.ParamName);
    }

    [Fact]
    public void Create_RejectsTooShort()
    {
        Assert.Throws<ArgumentException>(() => UserName.Create("abcd"));
    }

    [Fact]
    public void Create_RejectsTooLong()
    {
        Assert.Throws<ArgumentException>(() => UserName.Create(new string('a', 31)));
    }

    [Theory]
    [InlineData("alice@")]
    [InlineData("al#ice")]
    [InlineData("al$ice")]
    [InlineData("al ice")]
    public void Create_RejectsSpecialCharacters(string value)
    {
        Assert.Throws<ArgumentException>(() => UserName.Create(value));
    }

    [Fact]
    public void Equals_IsCaseInsensitive()
    {
        var left = UserName.Create("Alice");
        var right = UserName.Create("alice");

        Assert.Equal(left, right);
        Assert.Equal("Alice", left.Value);
    }
}
