using JTL.Module.UserContact.Contacts;
using JTL.Module.WorkItem.Domain;
using MediatR;
using WorkItemEntity = JTL.Module.WorkItem.Domain.WorkItem;

namespace JTL.Module.WorkItem.Application.Commands;

internal sealed record CreateWorkItemCommand(string Name, Guid AssigneeId) : IRequest<Guid>;

internal sealed class CreateWorkItemCommandHandler(
    IWorkItemRepository workItemRepository,
    IUserContact userContact)
    : IRequestHandler<CreateWorkItemCommand, Guid>
{
    public async Task<Guid> Handle(CreateWorkItemCommand request, CancellationToken cancellationToken)
    {
        AssigneeId assigneeId;
        try
        {
            assigneeId = AssigneeId.Create(request.AssigneeId);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidAssigneeIdException(ex.Message, ex);
        }

        if (!await userContact.IsUserExistsAsync(assigneeId.Value, cancellationToken))
        {
            throw new UserNotFoundException(assigneeId.Value);
        }

        WorkItemEntity workItem;
        try
        {
            workItem = WorkItemEntity.Create(assigneeId, request.Name);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidWorkItemNameException(ex.Message, ex);
        }

        await workItemRepository.CreateWorkItemAsync(workItem, cancellationToken);
        return workItem.Id;
    }
}
