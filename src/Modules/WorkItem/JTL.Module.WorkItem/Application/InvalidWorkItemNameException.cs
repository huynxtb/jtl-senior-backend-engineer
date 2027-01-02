namespace JTL.Module.WorkItem.Application;

internal sealed class InvalidWorkItemNameException(string message, Exception? innerException = null)
    : Exception(message, innerException);
