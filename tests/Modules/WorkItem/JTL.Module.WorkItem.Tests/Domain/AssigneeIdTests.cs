using JTL.Module.WorkItem.Domain;

namespace JTL.Module.WorkItem.Tests.Domain;

public class AssigneeIdTests
{
    [Fact]
    public void Create_AcceptsNonEmptyGuid()
    {
        var value = Guid.NewGuid();

        var assigneeId = AssigneeId.Create(value);

        Assert.Equal(value, assigneeId.Value);
    }

    [Fact]
    public void Create_RejectsEmptyGuid()
    {
        var ex = Assert.Throws<ArgumentException>(() => AssigneeId.Create(Guid.Empty));

        Assert.Equal("value", ex.ParamName);
    }

    [Fact]
    public void Equals_MatchesSameValue()
    {
        var value = Guid.NewGuid();
        var left = AssigneeId.Create(value);
        var right = AssigneeId.Create(value);

        Assert.Equal(left, right);
    }
}
