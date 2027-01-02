namespace JTL.Module.WorkItem.Domain;

internal sealed class WorkItem
{
    public Guid Id { get; private set; }

    public AssigneeId AssigneeId { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    private WorkItem()
    {
    }

    private WorkItem(Guid id, AssigneeId assigneeId, string name)
    {
        Id = id;
        AssigneeId = assigneeId;
        Name = name;
    }

    public static WorkItem Create(AssigneeId assigneeId, string name)
    {
        ArgumentNullException.ThrowIfNull(assigneeId);

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.", nameof(name));
        }

        return new WorkItem(Guid.NewGuid(), assigneeId, name.Trim());
    }
}
