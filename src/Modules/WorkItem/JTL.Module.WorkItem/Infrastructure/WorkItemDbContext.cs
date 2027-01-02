using Microsoft.EntityFrameworkCore;

namespace JTL.Module.WorkItem.Infrastructure;

public class WorkItemDbContext : DbContext
{
    public WorkItemDbContext(DbContextOptions<WorkItemDbContext> options)
        : base(options)
    {
    }
}
