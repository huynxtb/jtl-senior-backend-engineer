namespace JTL.Module.WorkItem.Application;

internal sealed class UserNotFoundException(Guid userId)
    : Exception($"User '{userId}' was not found.")
{
    public Guid UserId { get; } = userId;
}
