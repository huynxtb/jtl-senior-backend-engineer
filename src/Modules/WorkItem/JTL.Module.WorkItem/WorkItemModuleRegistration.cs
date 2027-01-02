using JTL.Module.WorkItem.Application.Queries;
using JTL.Module.WorkItem.Domain;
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

        services.AddScoped<IWorkItemRepository, WorkItemRepository>();
        services.AddScoped<IWorkItemReadStore, WorkItemReadStore>();

        return services;
    }
}
