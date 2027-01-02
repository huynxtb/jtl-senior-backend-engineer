using FastEndpoints;
using FastEndpoints.Swagger;
using JTL.Module.User;
using JTL.Module.WorkItem;

var builder = WebApplication.CreateBuilder(args);

builder.Services.SwaggerDocument(o =>
{
    o.EnableJWTBearerAuth = false;
    o.DocumentSettings = s =>
    {
        s.Title = "JTL API";
        s.Version = "v1";
    };
});

builder.Services.AddFastEndpoints(options =>
{
    options.Assemblies =
    [
        typeof(UserModuleRegistration).Assembly,
        typeof(WorkItemModuleRegistration).Assembly
    ];
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(UserModuleRegistration).Assembly,
        typeof(WorkItemModuleRegistration).Assembly);
});

builder.Services.AddUserModule();
builder.Services.AddWorkItemModule();

var app = builder.Build();

app.UseFastEndpoints()
    .UseSwaggerGen();

app.Run();
