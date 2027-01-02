namespace JTL.Module.WorkItem.Domain;

internal sealed class AssigneeId : IEquatable<AssigneeId>
{
    public Guid Value { get; }

    private AssigneeId(Guid value) => Value = value;

    public static AssigneeId Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("AssigneeId is required.", nameof(value));
        }

        return new AssigneeId(value);
    }

    public bool Equals(AssigneeId? other) => other is not null && Value == other.Value;

    public override bool Equals(object? obj) => obj is AssigneeId other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value.ToString();

    public static bool operator ==(AssigneeId? left, AssigneeId? right) => Equals(left, right);

    public static bool operator !=(AssigneeId? left, AssigneeId? right) => !Equals(left, right);
}
