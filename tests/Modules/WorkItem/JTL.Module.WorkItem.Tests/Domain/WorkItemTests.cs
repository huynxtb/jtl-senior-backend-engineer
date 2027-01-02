using JTL.Module.WorkItem.Domain;
using WorkItemEntity = JTL.Module.WorkItem.Domain.WorkItem;

namespace JTL.Module.WorkItem.Tests.Domain;

public class WorkItemTests
{
    [Fact]
    public void Create_SetsIdAssigneeAndName()
    {
        var assigneeId = AssigneeId.Create(Guid.NewGuid());

        var workItem = WorkItemEntity.Create(assigneeId, "  Fix login  ");

        Assert.NotEqual(Guid.Empty, workItem.Id);
        Assert.Equal(assigneeId, workItem.AssigneeId);
        Assert.Equal("Fix login", workItem.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsMissingName(string? name)
    {
        var assigneeId = AssigneeId.Create(Guid.NewGuid());

        var ex = Assert.Throws<ArgumentException>(() => WorkItemEntity.Create(assigneeId, name!));

        Assert.Equal("name", ex.ParamName);
    }
}
