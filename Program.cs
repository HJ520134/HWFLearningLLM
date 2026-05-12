using AgentFramework.Application;
using AgentFramework.Infrastructure;
using AgentFramework.Presentation;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

if (string.IsNullOrWhiteSpace(builder.Configuration["ASPNETCORE_URLS"]))
{
    builder.WebHost.UseUrls("http://localhost:5055");
}

builder.Services
    .AddPresentation()
    .AddInfrastructure(builder.Configuration)
    .AddApplication(builder.Configuration);

WebApplication app = builder.Build();

app.UsePresentation();

await app.RunAsync();
