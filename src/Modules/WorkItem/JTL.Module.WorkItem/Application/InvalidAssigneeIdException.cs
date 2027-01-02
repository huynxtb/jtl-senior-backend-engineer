namespace JTL.Module.WorkItem.Application;

internal sealed class InvalidAssigneeIdException(string message, Exception? innerException = null)
    : Exception(message, innerException);
