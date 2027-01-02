using FastEndpoints;
using JTL.Module.User;
using JTL.Module.WorkItem;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFastEndpoints();
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(UserModuleRegistration).Assembly,
        typeof(WorkItemModuleRegistration).Assembly);
});

builder.Services.AddUserModule();
builder.Services.AddWorkItemModule();

var app = builder.Build();

app.UseFastEndpoints();
app.Run();
