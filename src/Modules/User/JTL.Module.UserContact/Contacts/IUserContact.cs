namespace JTL.Module.UserContact.Contacts;

public interface IUserContact
{
    Task<bool> IsUserExistsAsync(Guid userId, CancellationToken ct);
}
