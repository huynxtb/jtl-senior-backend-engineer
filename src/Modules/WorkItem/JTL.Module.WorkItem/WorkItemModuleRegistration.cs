using JTL.Module.WorkItem.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JTL.Module.WorkItem;

public static class WorkItemModuleRegistration
{
    public static IServiceCollection AddWorkItemModule(this IServiceCollection services)
    {
        services.AddDbContext<WorkItemDbContext>(options =>
            options.UseInMemoryDatabase("WorkItem"));

        return services;
    }
}
